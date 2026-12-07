using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Reflection;
using System.Linq;
using System.Security.Cryptography;
using AFlashTool.Modular.Super;
using AFlashTool.Modular.Super.LpMake;

namespace OPFlashTool.Services
{
    // [新增] 定义单个分区的刷写动作
    public class SuperFlashAction
    {
        public string? PartitionName { get; set; }        // 分区名 (如 system_a)
        public string? FilePath { get; set; }             // 本地文件绝对路径
        public long RelativeSectorOffset { get; set; }   // 相对于 Super 分区头部的扇区偏移
        public long SizeInBytes { get; set; }            // 文件大小
        public string? DebugInfo { get; set; }            // 调试信息 (方便日志输出)
    }

    public class SuperMaker
    {
        private readonly Action<string> _log;
        // [新增] 记录参与构建的分区名称列表
        public List<string> ProcessedPartitions { get; private set; } = new List<string>();

        public SuperMaker(string binDir, Action<string> logCallback)
        {
            _log = logCallback ?? throw new ArgumentNullException(nameof(logCallback));
        }

        // [新增] 智能入口：从固件根目录构建 super.img
        public async Task<bool> MakeSuperFromDirectoryAsync(string rootDirectory, string outputDir)
        {
            // 隐藏：_log($"[SuperMaker] 启动智能构建模式 (根目录: {Path.GetFileName(rootDirectory)})");

            if (!Directory.Exists(rootDirectory))
            {
                _log("[Error] 目录不存在。");
                return false;
            }

            // 1. 自动寻找配置文件 (META/*.json)
            string metaDir = Path.Combine(rootDirectory, "META");
            string jsonPath = "";

            if (Directory.Exists(metaDir))
            {
                var jsonFiles = Directory.GetFiles(metaDir, "*.json");
                jsonPath = jsonFiles.FirstOrDefault(f => Path.GetFileName(f).StartsWith("super_def", StringComparison.OrdinalIgnoreCase));
                if (string.IsNullOrEmpty(jsonPath))
                {
                    jsonPath = jsonFiles.FirstOrDefault(f =>
                        !Path.GetFileName(f).Equals("config.json", StringComparison.OrdinalIgnoreCase) &&
                        !Path.GetFileName(f).Equals("manifest.json", StringComparison.OrdinalIgnoreCase)
                    );
                }
            }

            if (string.IsNullOrEmpty(jsonPath))
            {
                var rootJsons = Directory.GetFiles(rootDirectory, "*.json");
                jsonPath = rootJsons.FirstOrDefault(f => Path.GetFileName(f).StartsWith("super_def", StringComparison.OrdinalIgnoreCase));
            }

            if (string.IsNullOrEmpty(jsonPath) || !File.Exists(jsonPath))
            {
                _log("[Error] 无法找到有效的 super 分区定义文件 (.json)。请确保 META 文件夹中包含该文件。");
                return false;
            }

            // 隐藏：_log($"[锁定] 配置文件: {Path.GetFileName(jsonPath)}");

            // 2. 验证 IMAGES 目录 (仅做提示)
            string imagesDir = Path.Combine(rootDirectory, "IMAGES");
            if (!Directory.Exists(imagesDir))
            {
                _log("[警告] 根目录下未找到 IMAGES 文件夹，正在尝试继续...");
            }

            // 3. 调用核心构建方法
            return await MakeSuperImgAsync(jsonPath, outputDir, rootDirectory);
        }

        public async Task<bool> MakeSuperImgAsync(string jsonPath, string outputDir, string? imageRootDir = null)
        {
            string? temporaryOutput = null;
            try
            {
                if (string.IsNullOrWhiteSpace(jsonPath) || !File.Exists(jsonPath))
                    throw new FileNotFoundException("لم يتم العثور على ملف تعريف super_def.", jsonPath);

                jsonPath = Path.GetFullPath(jsonPath);
                string sourceRoot = Path.GetFullPath(
                    string.IsNullOrWhiteSpace(imageRootDir)
                        ? Path.GetDirectoryName(jsonPath)!
                        : imageRootDir);
                if (!Directory.Exists(sourceRoot))
                    throw new DirectoryNotFoundException("مجلد ملفات Firmware غير موجود: " + sourceRoot);

                string finalOutputDirectory = outputDir;
                if (string.IsNullOrWhiteSpace(finalOutputDirectory))
                {
                    string imagesDirectory = Path.Combine(sourceRoot, "IMAGES");
                    finalOutputDirectory = Directory.Exists(imagesDirectory) ? imagesDirectory : sourceRoot;
                }
                finalOutputDirectory = Path.GetFullPath(finalOutputDirectory);
                Directory.CreateDirectory(finalOutputDirectory);

                string outputPath = Path.Combine(finalOutputDirectory, "super.img");
                temporaryOutput = outputPath + ".building-" + Guid.NewGuid().ToString("N") + ".tmp";

                _log("[1/4] تحليل super_def والتحقق من ملفات الأقسام...");
                DynamicSuperPlan plan = await Task.Run(() => DynamicSuperPlanner.Create(sourceRoot, jsonPath));

                if (plan.BlockDeviceSize == 0 || plan.BlockDeviceSize > long.MaxValue)
                    throw new InvalidDataException("حجم super المحدد في ملف التعريف خارج النطاق المدعوم.");

                ProcessedPartitions.Clear();
                ProcessedPartitions.AddRange(
                    plan.Images.Select(image => image.PartitionName)
                        .Where(name => !string.IsNullOrWhiteSpace(name))
                        .Distinct(StringComparer.OrdinalIgnoreCase));

                _log($"[2/4] تحقق بنية LP: الحجم={plan.BlockDeviceSize:N0} بايت، أقسام ديناميكية={plan.Images.Count}، metadata={plan.MetadataImage.LongLength:N0} بايت.");
                ValidateSuperImagePlan(plan);

                long targetSize = checked((long)plan.BlockDeviceSize);
                string volumeRoot = Path.GetPathRoot(outputPath)
                    ?? throw new InvalidOperationException("تعذر تحديد وحدة التخزين الخاصة بمجلد الإخراج.");
                var drive = new DriveInfo(volumeRoot);
                if (drive.AvailableFreeSpace < targetSize)
                {
                    throw new IOException(
                        $"المساحة الحرة غير كافية لإنشاء super.img كامل. المطلوب قرابة {targetSize / 1024d / 1024 / 1024:F2} GB، والمتاح {drive.AvailableFreeSpace / 1024d / 1024 / 1024:F2} GB.");
                }

                _log("[3/4] إنشاء صورة super.img كاملة باستخدام محرك LP الداخلي؛ لا يلزم lpmake.exe خارجي.");
                await Task.Run(() => WriteSuperImage(plan, temporaryOutput, _log));

                _log("[4/4] التحقق النهائي من طول الملف وبيانات metadata...");
                VerifySuperImageFile(plan, temporaryOutput);

                // Preserve an existing output until the new image is fully built and verified.
                File.Move(temporaryOutput, outputPath, overwrite: true);
                temporaryOutput = null;

                _log($"[نجاح] تم إنشاء super.img والتحقق منه: {outputPath}");
                _log($"[معلومات] عدد الأقسام الديناميكية: {ProcessedPartitions.Count} | الحجم الكامل: {targetSize:N0} bytes");
                return true;
            }
            catch (Exception ex)
            {
                _log("[فشل] لم يتم اعتماد صورة super.img: " + ex.Message);
                return false;
            }
            finally
            {
                if (!string.IsNullOrWhiteSpace(temporaryOutput) && File.Exists(temporaryOutput))
                {
                    try
                    {
                        File.Delete(temporaryOutput);
                    }
                    catch (Exception cleanupError)
                    {
                        _log("[تحذير] تعذر حذف ملف البناء المؤقت: " + cleanupError.Message);
                    }
                }
            }
        }

        private static void ValidateSuperImagePlan(DynamicSuperPlan plan)
        {
            if (plan.MetadataImage == null || plan.MetadataImage.Length == 0)
                throw new InvalidDataException("LP metadata image فارغ.");

            if ((ulong)plan.MetadataImage.LongLength > plan.BlockDeviceSize)
                throw new InvalidDataException("حجم metadata أكبر من مساحة super الفعلية.");

            if (plan.Metadata.BlockDevices.Count != 1)
                throw new NotSupportedException("منشئ super.img الحالي يدعم جهاز super منطقيًا واحدًا فقط.");

            var ranges = new List<(ulong Start, ulong End, string Partition)>();
            foreach (DynamicSuperImage image in plan.Images)
            {
                if (image.ExpandedSize < 0)
                    throw new InvalidDataException($"حجم الصورة غير صالح للقسم {image.PartitionName}.");

                if (!string.IsNullOrWhiteSpace(image.SourcePath) && !File.Exists(image.SourcePath))
                    throw new FileNotFoundException($"ملف القسم غير موجود: {image.PartitionName}", image.SourcePath);

                LpMetadataPartition? partition = plan.Metadata.Partitions.FirstOrDefault(item =>
                    item.Name.Equals(image.PartitionName, StringComparison.Ordinal));
                if (partition == null)
                    throw new InvalidDataException($"القسم {image.PartitionName} غير موجود في LP metadata.");

                ulong allocatedBytes = 0;
                for (uint i = 0; i < partition.NumExtents; i++)
                {
                    int extentIndex = checked((int)(partition.FirstExtentIndex + i));
                    if (extentIndex < 0 || extentIndex >= plan.Metadata.Extents.Count)
                        throw new InvalidDataException($"فهرس extent خارج النطاق للقسم {image.PartitionName}.");

                    LpMetadataExtent extent = plan.Metadata.Extents[extentIndex];
                    if (extent.TargetType != LpMakeConstants.LP_TARGET_TYPE_LINEAR)
                        continue;

                    if (extent.TargetSource != 0)
                        throw new NotSupportedException($"القسم {image.PartitionName} يعتمد على جهاز كتلة إضافي غير مدعوم.");

                    ulong start = checked(extent.TargetData * (ulong)LpMakeConstants.LP_SECTOR_SIZE);
                    ulong length = checked(extent.NumSectors * (ulong)LpMakeConstants.LP_SECTOR_SIZE);
                    ulong end = checked(start + length);
                    if (start < (ulong)plan.MetadataImage.LongLength || end > plan.BlockDeviceSize)
                        throw new InvalidDataException($"extent للقسم {image.PartitionName} يتجاوز منطقة البيانات المسموح بها في super.");

                    allocatedBytes = checked(allocatedBytes + length);
                    ranges.Add((start, end, image.PartitionName));
                }

                if ((ulong)image.ExpandedSize > allocatedBytes)
                    throw new InvalidDataException(
                        $"حجم صورة {image.PartitionName} أكبر من المساحة المخصصة لها: {image.ExpandedSize} > {allocatedBytes}.");
            }

            var ordered = ranges.OrderBy(range => range.Start).ThenBy(range => range.End).ToArray();
            for (int i = 1; i < ordered.Length; i++)
            {
                if (ordered[i].Start < ordered[i - 1].End)
                {
                    throw new InvalidDataException(
                        $"تداخل extents بين القسمين {ordered[i - 1].Partition} و{ordered[i].Partition}؛ تم إيقاف البناء لمنع تلف الصورة.");
                }
            }
        }

        private static void WriteSuperImage(
            DynamicSuperPlan plan,
            string outputPath,
            Action<string> log)
        {
            const int bufferSize = 4 * 1024 * 1024;
            byte[] buffer = new byte[bufferSize];

            using var output = new FileStream(
                outputPath,
                FileMode.CreateNew,
                FileAccess.ReadWrite,
                FileShare.None,
                bufferSize,
                FileOptions.RandomAccess);

            output.SetLength(checked((long)plan.BlockDeviceSize));
            output.Position = 0;
            output.Write(plan.MetadataImage, 0, plan.MetadataImage.Length);

            foreach (DynamicSuperImage image in plan.Images)
            {
                LpMetadataPartition partition = plan.Metadata.Partitions.First(item =>
                    item.Name.Equals(image.PartitionName, StringComparison.Ordinal));

                if (image.ExpandedSize == 0 || string.IsNullOrWhiteSpace(image.SourcePath))
                {
                    log($"[فارغ] {image.PartitionName}: لا توجد صورة مصدر؛ ستظل extents بصفر كما يحدد ملف التعريف.");
                    continue;
                }

                log($"[كتابة] {image.PartitionName}: {image.ExpandedSize:N0} بايت من {Path.GetFileName(image.SourcePath)}");
                using Stream source = DynamicSuperPlanner.OpenExpandedImage(image);
                long remainingSource = image.ExpandedSize;
                long writtenSource = 0;
                var writtenRanges = new List<(long Offset, long Length)>();

                using IncrementalHash sourceHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
                for (uint i = 0; i < partition.NumExtents && remainingSource > 0; i++)
                {
                    LpMetadataExtent extent = plan.Metadata.Extents[
                        checked((int)(partition.FirstExtentIndex + i))];
                    if (extent.TargetType != LpMakeConstants.LP_TARGET_TYPE_LINEAR)
                        continue;

                    long extentOffset = checked((long)(extent.TargetData * (ulong)LpMakeConstants.LP_SECTOR_SIZE));
                    ulong extentLength = checked(extent.NumSectors * (ulong)LpMakeConstants.LP_SECTOR_SIZE);
                    long bytesToCopy = checked((long)Math.Min(extentLength, (ulong)remainingSource));
                    writtenRanges.Add((extentOffset, bytesToCopy));

                    output.Position = extentOffset;
                    while (bytesToCopy > 0)
                    {
                        int wanted = (int)Math.Min(buffer.Length, bytesToCopy);
                        int read = source.Read(buffer, 0, wanted);
                        if (read <= 0)
                        {
                            throw new EndOfStreamException(
                                $"انتهت بيانات الصورة قبل اكتمال القسم {image.PartitionName}.");
                        }

                        output.Write(buffer, 0, read);
                        sourceHash.AppendData(buffer, 0, read);
                        bytesToCopy -= read;
                        remainingSource -= read;
                        writtenSource += read;
                    }
                    // The unused tail of each extent remains zero-filled in the new image.
                }

                if (remainingSource != 0)
                {
                    throw new EndOfStreamException(
                        $"لم تتم كتابة كامل صورة القسم {image.PartitionName}. المتبقي: {remainingSource} بايت.");
                }

                byte[] expectedDigest = sourceHash.GetHashAndReset();

                // Read back the exact ranges written to the output and compare them with the source stream.
                output.Flush();
                using IncrementalHash outputHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
                foreach ((long rangeOffset, long rangeLength) in writtenRanges)
                {
                    output.Position = rangeOffset;
                    long remaining = rangeLength;
                    while (remaining > 0)
                    {
                        int wanted = (int)Math.Min(buffer.Length, remaining);
                        int read = output.Read(buffer, 0, wanted);
                        if (read <= 0)
                        {
                            throw new EndOfStreamException(
                                $"تعذرت قراءة بيانات القسم {image.PartitionName} من super.img للتحقق.");
                        }

                        outputHash.AppendData(buffer, 0, read);
                        remaining -= read;
                    }
                }

                byte[] actualDigest = outputHash.GetHashAndReset();
                if (!CryptographicOperations.FixedTimeEquals(expectedDigest, actualDigest))
                {
                    throw new InvalidDataException(
                        $"فشل تحقق SHA-256 بعد كتابة القسم {image.PartitionName} إلى super.img.");
                }

                string digest = Convert.ToHexString(actualDigest).ToLowerInvariant();
                log($"[نجاح تحقق SHA-256] {image.PartitionName}: تمت كتابة وقراءة {writtenSource:N0} بايت والتحقق من تطابقها ({digest}).");
            }

            output.Flush(flushToDisk: true);
        }

                private static void VerifySuperImageFile(DynamicSuperPlan plan, string outputPath)
        {
            var info = new FileInfo(outputPath);
            if (!info.Exists || info.Length != checked((long)plan.BlockDeviceSize))
            {
                throw new InvalidDataException(
                    $"حجم super.img النهائي غير مطابق. المطلوب {plan.BlockDeviceSize}، الناتج {(info.Exists ? info.Length : 0)}.");
            }

            byte[] metadata = new byte[plan.MetadataImage.Length];
            using var input = new FileStream(outputPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            int offset = 0;
            while (offset < metadata.Length)
            {
                int read = input.Read(metadata, offset, metadata.Length - offset);
                if (read == 0)
                    throw new EndOfStreamException("تعذر قراءة metadata من super.img بعد الكتابة.");
                offset += read;
            }

            if (!metadata.AsSpan().SequenceEqual(plan.MetadataImage))
                throw new InvalidDataException("بيانات LP metadata في super.img لا تطابق metadata التي تم إنشاؤها.");

        }

    }

    // --- JSON 数据模型 ---

    public class SuperDef
    {
        [JsonPropertyName("super_meta")]
        public SuperMeta? Meta { get; set; }

        [JsonPropertyName("block_devices")]
        public List<BlockDevice>? BlockDevices { get; set; }

        [JsonPropertyName("groups")]
        public List<Group>? Groups { get; set; }

        [JsonPropertyName("partitions")]
        public List<Partition>? Partitions { get; set; }
    }

    public class SuperMeta
    {
        [JsonPropertyName("path")]
        public string? Path { get; set; }

        [JsonPropertyName("size")]
        public string? Size { get; set; }
    }

    public class BlockDevice
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("size")]
        public string Size { get; set; } = "0";

        [JsonPropertyName("alignment")]
        public string Alignment { get; set; } = "0";
    }

    public class Group
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("maximum_size")]
        public string MaximumSize { get; set; } = "0";
    }

    public class Partition
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("group_name")]
        public string GroupName { get; set; } = "";

        [JsonPropertyName("group")]
        public string Group { get; set; } = "";

        [JsonPropertyName("size")]
        public string Size { get; set; } = "0";

        [JsonPropertyName("path")]
        public string? Path { get; set; }
    }

    public static class SparseImageHandler
    {
        private const uint SPARSE_HEADER_MAGIC = 0xED26FF3A;
        private const ushort CHUNK_TYPE_RAW = 0xCAC1;
        private const ushort CHUNK_TYPE_FILL = 0xCAC2;
        private const ushort CHUNK_TYPE_DONT_CARE = 0xCAC3;
        private const ushort CHUNK_TYPE_CRC32 = 0xCAC4;

        public static bool IsSparseImage(string path)
        {
            try
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                using (var br = new BinaryReader(fs))
                {
                    if (fs.Length < 28) return false;
                    uint magic = br.ReadUInt32();
                    return magic == SPARSE_HEADER_MAGIC;
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool Unsparse(string inputPath, string outputPath)
        {
            try
            {
                using (var fsIn = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
                using (var br = new BinaryReader(fsIn))
                using (var fsOut = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                using (var bw = new BinaryWriter(fsOut))
                {
                    // Read Header
                    uint magic = br.ReadUInt32();
                    if (magic != SPARSE_HEADER_MAGIC) return false;

                    ushort major = br.ReadUInt16();
                    ushort minor = br.ReadUInt16();
                    ushort fileHdrSz = br.ReadUInt16();
                    ushort chunkHdrSz = br.ReadUInt16();
                    uint blkSz = br.ReadUInt32();
                    uint totalBlks = br.ReadUInt32();
                    uint totalChunks = br.ReadUInt32();
                    uint checksum = br.ReadUInt32();

                    // Skip to first chunk
                    fsIn.Seek(fileHdrSz, SeekOrigin.Begin);

                    for (int i = 0; i < totalChunks; i++)
                    {
                        ushort chunkType = br.ReadUInt16();
                        ushort reserved1 = br.ReadUInt16();
                        uint chunkSz = br.ReadUInt32(); // in blocks
                        uint totalSz = br.ReadUInt32(); // in bytes (header + data)

                        long dataSz = totalSz - chunkHdrSz;

                        switch (chunkType)
                        {
                            case CHUNK_TYPE_RAW:
                                {
                                    long remaining = dataSz;
                                    byte[] buffer = new byte[4096 * 1024]; // 4MB buffer
                                    while (remaining > 0)
                                    {
                                        int count = (int)Math.Min(remaining, buffer.Length);
                                        int read = br.Read(buffer, 0, count);
                                        bw.Write(buffer, 0, read);
                                        remaining -= read;
                                    }
                                    break;
                                }
                            case CHUNK_TYPE_FILL:
                                {
                                    uint fillVal = br.ReadUInt32();
                                    byte[] fillBytes = BitConverter.GetBytes(fillVal);
                                    // Fill chunkSz * blkSz bytes
                                    // Writing byte by byte is slow, optimize this
                                    byte[] blockBuffer = new byte[blkSz];
                                    for(int k=0; k<blkSz; k+=4)
                                        Array.Copy(fillBytes, 0, blockBuffer, k, 4);
                                    
                                    for(int j=0; j<chunkSz; j++)
                                        bw.Write(blockBuffer);
                                    
                                    break;
                                }
                            case CHUNK_TYPE_DONT_CARE:
                                {
                                    // For raw image, we should write zeros to preserve offset
                                    long bytesToSkip = (long)chunkSz * blkSz;
                                    // Efficiently write zeros
                                    byte[] zeroBuffer = new byte[Math.Min(bytesToSkip, 4096 * 1024)]; // 4MB chunks
                                    Array.Clear(zeroBuffer, 0, zeroBuffer.Length);
                                    while (bytesToSkip > 0)
                                    {
                                        int count = (int)Math.Min(bytesToSkip, zeroBuffer.Length);
                                        bw.Write(zeroBuffer, 0, count);
                                        bytesToSkip -= count;
                                    }
                                    break;
                                }
                            case CHUNK_TYPE_CRC32:
                                {
                                    // Skip
                                    br.ReadBytes((int)dataSz);
                                    break;
                                }
                            default:
                                // Unknown chunk type
                                return false;
                        }
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
