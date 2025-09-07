using HandlerDB;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Linq;
using System.Collections.Generic;

namespace HandlerData.Materials
{
    [Serializable]
    public class Material
    {
        public MaterialCarryInfo _MaterialInfo { get; set; }
        public Material() 
        {
            _MaterialInfo = new MaterialCarryInfo();
            _MaterialInfo._LoadTime = DateTime.Now;//上料时间
        }
        /// <summary>
        /// 获取当前物料在温度盘上的时间  单位 秒
        /// </summary>
        /// <returns></returns>
        public double GetMaterialHeatingTime()
        {
            return (DateTime.Now - _MaterialInfo._StartTime_Temp).TotalSeconds;
        }
    }

    /// <summary>
    /// 安全的物料数据存储管理器
    /// </summary>
    public class SafeMaterialStorage : IDisposable
    {
        public static bool _IsInitFromFile = false;
        public static bool _IsHaveMaterials { get; private set; } = false;
        private readonly string _MainFilePath;
        private readonly string _TempFilePath;
        private readonly string _BackupFilePath;
        private readonly int _Row;
        private readonly int _Col;
        private Material[,] _MemoryCache;
        /// <summary>
        /// 上料区域 物料去向
        /// </summary>
        private LoadMaterialDestination _LoadMaterialDestinationCache = LoadMaterialDestination.Unknown;
        /// <summary>
        /// 下料区域 物料去向
        /// </summary>
        private ULoadMaterialDestination _ULoadMaterialDestinationCache = ULoadMaterialDestination.RotationModule;
        /// <summary>
        /// 上料吸嘴取料时间
        /// </summary>
        private DateTime _NozzleTakeTimeCache = DateTime.MinValue;

        private readonly object _WriteLock = new object();
        private readonly object _CacheLock = new object();
        private bool _Disposed = false;

        public SafeMaterialStorage(string filePath, int rowCount, int colCount)
        {
            _MainFilePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
            _Row = rowCount > 0 ? rowCount : throw new ArgumentOutOfRangeException(nameof(rowCount), "行数必须大于0");
            _Col = colCount > 0 ? colCount : throw new ArgumentOutOfRangeException(nameof(colCount), "列数必须大于0");

            var directory = Path.GetDirectoryName(filePath) ?? string.Empty;
            var fileName = Path.GetFileNameWithoutExtension(filePath);

            _TempFilePath = Path.Combine(directory, $"{fileName}.tmp");
            _BackupFilePath = Path.Combine(directory, $"{fileName}.bak");
            LoadAndRecoverData();
        }

        /// <summary>
        /// 获取内存中的最新数据缓存（null 表示对应位置无料）
        /// </summary>
        public Material[,] GetMemoryCache()
        {
            lock (_CacheLock)
            {
                SyncStaticFieldsWithCache();
                return (Material[,])_MemoryCache.Clone();
            }
        }
        /// <summary>
        /// 获取当前物料去向静态值
        /// </summary>
        public LoadMaterialDestination GetLoadMaterialDestination()
        {
            lock (_CacheLock)
            {
                return _LoadMaterialDestinationCache;
            }
        }

        /// <summary>
        /// 获取当前吸嘴吸取物料时间静态值
        /// </summary>
        public DateTime GetNozzleTakeTime()
        {
            lock (_CacheLock)
            {
                return _NozzleTakeTimeCache;
            }
        }

        /// <summary>
        /// 更新物料去向静态值并保存
        /// </summary>
        public void UpdateLoadMaterialDestination(LoadMaterialDestination destination)
        {
            lock (_CacheLock)
            {
                _LoadMaterialDestinationCache = destination;
                MaterialCarryInfo._LoadMaterialDestination = destination;
            }
            SaveStaticFields();
        }

        /// <summary>
        /// 更新吸嘴吸取物料时间静态值并保存
        /// </summary>
        public void UpdateNozzleTakeTime(DateTime time)
        {
            // 校验时间合法性
            ValidateDateTime(time, nameof(time));

            lock (_CacheLock)
            {
                _NozzleTakeTimeCache = time;
                MaterialCarryInfo._NozzleTakeTime = time;
            }
            SaveStaticFields();
        }

        /// <summary>
        /// 更新指定位置物料（支持传入 null 表示无料）
        /// </summary>
        public void UpdateMaterial(int row, int col, Material material)
        {
            // 校验索引合法性
            if (row < 0 || row >= _Row || col < 0 || col >= _Col)
                return;

            // 备份旧数据
            Material[,] oldCache = null;
            LoadMaterialDestination oldDest;
            DateTime oldTime;

            lock (_CacheLock)
            {
                _LoadMaterialDestinationCache = MaterialCarryInfo._LoadMaterialDestination;
                _ULoadMaterialDestinationCache = MaterialCarryInfo._ULoadMaterialDestination;
                _NozzleTakeTimeCache = MaterialCarryInfo._NozzleTakeTime;

                oldCache = (Material[,])_MemoryCache.Clone();
                oldDest = _LoadMaterialDestinationCache;
                oldTime = _NozzleTakeTimeCache;
                // 更新缓存
                _MemoryCache[row, col] = material == null ? null : DeepClone(material);
            }

            lock (_WriteLock)
            {
                try
                {
                    // 写入临时文件
                    using (var stream = new FileStream(_TempFilePath, FileMode.Create, FileAccess.Write))
                    using (var writer = new BinaryWriter(stream))
                    {
                        WriteDataToStream(writer, _MemoryCache, _LoadMaterialDestinationCache, _ULoadMaterialDestinationCache, _NozzleTakeTimeCache);
                        stream.Flush(true);
                    }

                    // 备份主文件
                    if (File.Exists(_MainFilePath))
                    {
                        File.Copy(_MainFilePath, _BackupFilePath, overwrite: true);
                    }

                    // 替换主文件
                    if (File.Exists(_MainFilePath))
                    {
                        File.Delete(_MainFilePath);
                    }
                    File.Move(_TempFilePath, _MainFilePath);
                }
                catch (Exception ex)
                {
                    // 回滚数据
                    lock (_CacheLock)
                    {
                        _MemoryCache = oldCache;
                        _LoadMaterialDestinationCache = oldDest;
                        _NozzleTakeTimeCache = oldTime;
                        MaterialCarryInfo._LoadMaterialDestination = oldDest;
                        MaterialCarryInfo._NozzleTakeTime = oldTime;
                    }
                    // 记录错误日志
                    var errorMsg = $"更新物料（行：{row}，列：{col}，是否无料：{material == null}）失败: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\r\n" + $"异常信息：{ex.Message}\r\n堆栈跟踪：{ex.StackTrace}\r\n";
                    File.AppendAllText($"{_MainFilePath}.error.log", errorMsg);
                    //throw new InvalidOperationException($"物料更新失败（行{row}列{col}）", ex);
                }
            }
        }

        /// <summary>
        /// 批量更新物料（高效处理多位置无料/有料场景）
        /// </summary>
        public void UpdateAllMaterials(Material[,] materials)
        {
            if (materials == null)
                return;

            int rowCount = materials.GetLength(0);
            int colCount = materials.GetLength(1);
            if (rowCount <= 0 || rowCount > _Row || colCount <= 0 || colCount > _Col)
                return;
            Material[,] oldCache = null;
            LoadMaterialDestination oldDest;
            ULoadMaterialDestination oldUDest;
            DateTime oldTime;
            int emptyCount = 0;
            lock (_CacheLock)
            {
                _LoadMaterialDestinationCache = MaterialCarryInfo._LoadMaterialDestination;
                _NozzleTakeTimeCache = MaterialCarryInfo._NozzleTakeTime;

                oldCache = (Material[,])_MemoryCache.Clone();
                oldDest = _LoadMaterialDestinationCache;
                oldUDest = _ULoadMaterialDestinationCache;
                oldTime = _NozzleTakeTimeCache;
                for (int i = 0; i < rowCount; i++)
                {
                    for (int j = 0; j < colCount; j++)
                    {
                        var material = materials[i, j];
                        if (material == null)
                        {
                            _MemoryCache[i, j] = null;
                            emptyCount++;
                        }
                        else
                        {
                            _MemoryCache[i, j] = DeepClone(material);
                        }
                    }
                }
            }

            lock (_WriteLock)
            {
                try
                {
                    // 写入临时文件
                    using (var stream = new FileStream(_TempFilePath, FileMode.Create, FileAccess.Write))
                    using (var writer = new BinaryWriter(stream))
                    {
                        WriteDataToStream(writer, _MemoryCache, _LoadMaterialDestinationCache,_ULoadMaterialDestinationCache, _NozzleTakeTimeCache);
                        stream.Flush(true);
                    }

                    if (File.Exists(_MainFilePath))
                    {
                        File.Copy(_MainFilePath, _BackupFilePath, overwrite: true);
                    }

                    if (File.Exists(_MainFilePath))
                    {
                        File.Delete(_MainFilePath);
                    }
                    File.Move(_TempFilePath, _MainFilePath);
                }
                catch (Exception ex)
                {
                    // 回滚数据
                    lock (_CacheLock)
                    {
                        _MemoryCache = oldCache;
                        _LoadMaterialDestinationCache = oldDest;
                        _ULoadMaterialDestinationCache = oldUDest;
                        _NozzleTakeTimeCache = oldTime;
                        MaterialCarryInfo._LoadMaterialDestination = oldDest;
                        MaterialCarryInfo._ULoadMaterialDestination = oldUDest;
                        MaterialCarryInfo._NozzleTakeTime = oldTime;
                    }
                    var errorMsg = $"批量更新物料失败: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\r\n" + $"更新范围: 共 {rowCount * colCount} 条，无料数量: {emptyCount}\r\n" + $"异常信息: {ex.Message}\r\n" +  $"堆栈跟踪: {ex.StackTrace}\r\n";
                    File.AppendAllText($"{_MainFilePath}.error.log", errorMsg);
                }
            }
        }

        /// <summary>
        /// 专门保存静态字段（同时保留物料的 null 状态）
        /// </summary>
        private void SaveStaticFields()
        {
            lock (_WriteLock)
            {
                try
                {
                    using (var stream = new FileStream(_TempFilePath, FileMode.Create, FileAccess.Write))
                    using (var writer = new BinaryWriter(stream))
                    {
                        lock (_CacheLock)
                        {
                            WriteDataToStream(writer, _MemoryCache, _LoadMaterialDestinationCache, _ULoadMaterialDestinationCache, _NozzleTakeTimeCache);
                        }
                        stream.Flush(true);
                    }

                    if (File.Exists(_MainFilePath))
                    {
                        File.Copy(_MainFilePath, _BackupFilePath, overwrite: true);
                    }

                    if (File.Exists(_MainFilePath))
                    {
                        File.Delete(_MainFilePath);
                    }
                    File.Move(_TempFilePath, _MainFilePath);
                }
                catch (Exception ex)
                {
                    var errorMsg = $"保存静态字段（当前物料去向：{_LoadMaterialDestinationCache}，吸取时间：{_NozzleTakeTimeCache}）失败: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\r\n" + $"异常信息：{ex.Message}\r\n堆栈跟踪：{ex.StackTrace}\r\n";
                    File.AppendAllText($"{_MainFilePath}.error.log", errorMsg);
                }
            }
        }

        /// <summary>
        /// 加载数据并自动恢复（确保 null 无料状态正确还原）
        /// </summary>
        private void LoadAndRecoverData()
        {
            var recoveryPaths = new[] { _MainFilePath, _BackupFilePath, _TempFilePath };
            foreach (var path in recoveryPaths)
            {
                if (File.Exists(path))
                {
                    try
                    {
                        var (materials, Loaddest, ULoaddest, time) = LoadDataFromStream(path);
                        lock (_CacheLock)
                        {
                            _MemoryCache = materials;
                            _LoadMaterialDestinationCache = Loaddest;
                            _ULoadMaterialDestinationCache = ULoaddest;
                            _NozzleTakeTimeCache = time;
                            MaterialCarryInfo._LoadMaterialDestination = Loaddest;
                            MaterialCarryInfo._ULoadMaterialDestination = ULoaddest;
                            MaterialCarryInfo._NozzleTakeTime = time;
                        }
                        int emptyCount = 0;
                        for (int i = 0; i < _Row; i++)
                            for (int j = 0; j < _Col; j++)
                                if (materials[i, j] == null) emptyCount++;

                        File.AppendAllText($"{_MainFilePath}.recover.log",$"从{path}恢复成功: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\r\n" + $"恢复数据：共{_Row * _Col}个位置，无料{emptyCount}个，有料{_Row * _Col - emptyCount}个\r\n");
                        return;
                    }
                    catch (Exception ex)
                    {
                        _MemoryCache = new Material[_Row, _Col];
                        File.AppendAllText($"{_MainFilePath}.recover.log", $"从{path}恢复失败: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\r\n" + $"异常信息：{ex.Message}\r\n堆栈跟踪：{ex.StackTrace}\r\n");
                    }
                }
            }

            // 所有恢复失败：初始化空缓存
            lock (_CacheLock)
            {
                _MemoryCache = new Material[_Row, _Col];
                //_LoadMaterialDestinationCache = LoadMaterialDestination.Unknown;
                //_NozzleTakeTimeCache = DateTime.MinValue;
                //MaterialCarryInfo._LoadMaterialDestination = _LoadMaterialDestinationCache;
                //MaterialCarryInfo._NozzleTakeTime = _NozzleTakeTimeCache;
            }
            File.AppendAllText($"{_MainFilePath}.recover.log",$"所有文件恢复失败 （文件不存在)，初始化新缓存: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\r\n" + $"初始状态：共{_Row * _Col}个位置，全部为无料\r\n");
        }

        /// <summary>
        /// 从文件加载数据（确保 null 无料状态正确反序列化）
        /// </summary>
        private (Material[,] materials, LoadMaterialDestination destination,ULoadMaterialDestination ULoadDestination, DateTime nozzleTime) LoadDataFromStream(string filePath)
        {
            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            using (var reader = new BinaryReader(stream))
            {
                // 验证文件标识
                if (reader.ReadInt32() != 0x54524159)
                    throw new InvalidDataException("无效的物料文件格式（非TRAY标识）");

                // 验证版本号
                int version = reader.ReadInt32();
                if (version != 1)
                    throw new InvalidDataException($"不支持的文件版本：{version}（当前仅支持版本1）");

                // 验证行列数
                int fileRowCount = reader.ReadInt32();
                int fileColCount = reader.ReadInt32();
                if (fileRowCount != _Row || fileColCount != _Col)
                    throw new InvalidDataException($"文件行列数与配置不符：文件（{fileRowCount}行×{fileColCount}列），当前配置（{_Row}行×{_Col}列）");

                // 验证数据完整性
                int checksumLength = reader.ReadInt32();
                byte[] storedChecksum = reader.ReadBytes(checksumLength);
                byte[] data = reader.ReadBytes((int)(stream.Length - stream.Position));

                using (var sha256 = SHA256.Create())
                {
                    byte[] calculatedChecksum = sha256.ComputeHash(data);
                    if (!storedChecksum.SequenceEqual(calculatedChecksum))
                        throw new InvalidDataException("数据校验失败（文件可能被篡改或损坏）");
                }

                // 反序列化数据
                using (var ms = new MemoryStream(data))
                using (var dataReader = new BinaryReader(ms))
                {
                    var destination = (LoadMaterialDestination)dataReader.ReadInt32();
                    var Udestination = (ULoadMaterialDestination)dataReader.ReadInt32();
                    long nozzleTimeTicks = dataReader.ReadInt64();

                    if (!IsValidTicks(nozzleTimeTicks))
                        throw new InvalidDataException($"无效的吸嘴时间Ticks值：{nozzleTimeTicks}");
                    var nozzleTime = new DateTime(nozzleTimeTicks);

                    var materials = new Material[_Row, _Col];
                    for (int i = 0; i < _Row; i++)
                    {
                        for (int j = 0; j < _Col; j++)
                        {
                            materials[i, j] = ReadMaterial(dataReader);
                            if (materials[i, j] != null && _IsHaveMaterials == false)
                                _IsHaveMaterials = true;
                        }
                    }
                    return (materials, destination, Udestination, nozzleTime);
                }
            }
        }

        /// <summary>
        /// 将数据写入流（确保 null 无料状态正确序列化）
        /// </summary>
        private void WriteDataToStream(BinaryWriter writer, Material[,] materials,LoadMaterialDestination LoadDestination,ULoadMaterialDestination uLoadDestination, DateTime nozzleTime)
        {
            // 写入文件标识和版本号
            writer.Write(0x54524159); // "TRAY"
            writer.Write(1); // 版本号

            // 写入行列数
            writer.Write(_Row);
            writer.Write(_Col);

            // 序列化所有数据到内存流
            using (var ms = new MemoryStream())
            using (var dataWriter = new BinaryWriter(ms))
            {
                // 1. 序列化静态字段
                dataWriter.Write((int)LoadDestination);
                dataWriter.Write((int)uLoadDestination);

                // 校验并写入吸嘴时间
                ValidateDateTime(nozzleTime, nameof(nozzleTime));
                dataWriter.Write(nozzleTime.Ticks);

                // 2. 序列化物料数组
                for (int i = 0; i < _Row; i++)
                {
                    for (int j = 0; j < _Col; j++)
                    {
                        WriteMaterial(dataWriter, materials[i, j]);
                    }
                }

                // 3. 计算并写入校验和
                byte[] data = ms.ToArray();
                using (var sha256 = SHA256.Create())
                {
                    byte[] checksum = sha256.ComputeHash(data);
                    writer.Write(checksum.Length);
                    writer.Write(checksum);
                }
                // 4. 写入实际数据
                writer.Write(data);
            }
        }

        /// <summary>
        /// 序列化 Material 对象
        /// </summary>
        private void WriteMaterial(BinaryWriter writer, Material material)
        {
            bool isEmpty = material == null;
            writer.Write(isEmpty);

            if (!isEmpty)
            {
                WriteMaterialCarryInfo(writer, material._MaterialInfo);
            }
        }

        /// <summary>
        /// 反序列化 Material 对象
        /// </summary>
        private Material ReadMaterial(BinaryReader reader)
        {
            bool isEmpty = reader.ReadBoolean();
            if (isEmpty)
            {
                return null;
            }

            return new Material
            {
                _MaterialInfo = ReadMaterialCarryInfo(reader)
            };
        }

        /// <summary>
        /// 序列化 MaterialCarryInfo 对象
        /// </summary>
        private void WriteMaterialCarryInfo(BinaryWriter writer, MaterialCarryInfo info)
        {
            bool isNull = info == null;
            writer.Write(isNull);

            if (!isNull)
            {
                // 校验时间字段合法性
                ValidateDateTime(info._StartTime_Temp, nameof(info._StartTime_Temp));
                ValidateDateTime(info._EndTime_Temp, nameof(info._EndTime_Temp));
                ValidateDateTime(info._StartTime_Test, nameof(info._StartTime_Test));
                ValidateDateTime(info._EndTime_Test, nameof(info._EndTime_Test));

                // 按顺序写入所有字段（与反序列化顺序严格一致）
                writer.Write(info._Name ?? string.Empty);
                writer.Write(info._InLoadTrayId);
                writer.Write(info._BatchNumber ?? string.Empty);
                writer.Write(info._SubBatchNumber ?? string.Empty);
                writer.Write(info._Customer ?? string.Empty);
                writer.Write(info._TempTrayName ?? string.Empty);
                writer.Write(info._StartTime_Temp.Ticks);
                writer.Write(info._EndTime_Temp.Ticks);
                writer.Write(info._Sn ?? string.Empty);
                writer.Write(info._TestResult ?? string.Empty);
                writer.Write(info._TestChannel ?? string.Empty);
                writer.Write(info._StartTime_Test.Ticks);
                writer.Write(info._EndTime_Test.Ticks);
                writer.Write(info._UloadTrayName ?? string.Empty);
            }
        }

        /// <summary>
        /// 反序列化 MaterialCarryInfo 对象（已修复字段顺序）
        /// </summary>
        private MaterialCarryInfo ReadMaterialCarryInfo(BinaryReader reader)
        {
            bool isNull = reader.ReadBoolean();
            if (isNull)
            {
                return null;
            }
            string name = reader.ReadString();
            short inLoadTrayId = reader.ReadInt16();
            string batchNumber = reader.ReadString();
            string subBatchNumber = reader.ReadString();
            string customer = reader.ReadString();
            string tempTrayName = reader.ReadString();

            // 读取并校验时间字段
            long startTimeTempTicks = reader.ReadInt64();
            if (!IsValidTicks(startTimeTempTicks))
                throw new InvalidDataException($"无效的_StartTime_Temp Ticks值：{startTimeTempTicks}");
            DateTime startTimeTemp = new DateTime(startTimeTempTicks);

            long endTimeTempTicks = reader.ReadInt64();
            if (!IsValidTicks(endTimeTempTicks))
                throw new InvalidDataException($"无效的_EndTime_Temp Ticks值：{endTimeTempTicks}");
            DateTime endTimeTemp = new DateTime(endTimeTempTicks);

            string sn = reader.ReadString();
            string testResult = reader.ReadString();
            string testChannel = reader.ReadString();

            long startTimeTestTicks = reader.ReadInt64();
            if (!IsValidTicks(startTimeTestTicks))
                throw new InvalidDataException($"无效的_StartTime_Test Ticks值：{startTimeTestTicks}");
            DateTime startTimeTest = new DateTime(startTimeTestTicks);

            long endTimeTestTicks = reader.ReadInt64();
            if (!IsValidTicks(endTimeTestTicks))
                throw new InvalidDataException($"无效的_EndTime_Test Ticks值：{endTimeTestTicks}");
            DateTime endTimeTest = new DateTime(endTimeTestTicks);

            string uloadTrayName = reader.ReadString();

            // 还原字段（空字符串转 null）
            return new MaterialCarryInfo
            {
                _Name = string.IsNullOrEmpty(name) ? null : name,
                _InLoadTrayId = inLoadTrayId,
                _BatchNumber = string.IsNullOrEmpty(batchNumber) ? null : batchNumber,
                _SubBatchNumber = string.IsNullOrEmpty(subBatchNumber) ? null : subBatchNumber,
                _Customer = string.IsNullOrEmpty(customer) ? null : customer,
                _TempTrayName = string.IsNullOrEmpty(tempTrayName) ? null : tempTrayName,
                _StartTime_Temp = startTimeTemp,
                _EndTime_Temp = endTimeTemp,
                _Sn = string.IsNullOrEmpty(sn) ? null : sn,
                _TestResult = string.IsNullOrEmpty(testResult) ? null : testResult,
                _TestChannel = string.IsNullOrEmpty(testChannel) ? null : testChannel,
                _StartTime_Test = startTimeTest,
                _EndTime_Test = endTimeTest,
                _UloadTrayName = string.IsNullOrEmpty(uloadTrayName) ? null : uloadTrayName
            };
        }

        /// <summary>
        /// 深拷贝 Material 对象
        /// </summary>
        private Material DeepClone(Material material)
        {
            if (material == null)
                return null;

            return new Material
            {
                _MaterialInfo = material._MaterialInfo == null ? null : new MaterialCarryInfo
                {
                    _Name = material._MaterialInfo._Name,
                    _InLoadTrayId = material._MaterialInfo._InLoadTrayId,
                    _BatchNumber = material._MaterialInfo._BatchNumber,
                    _SubBatchNumber = material._MaterialInfo._SubBatchNumber,
                    _Customer = material._MaterialInfo._Customer,
                    _TempTrayName = material._MaterialInfo._TempTrayName,
                    _StartTime_Temp = material._MaterialInfo._StartTime_Temp,
                    _EndTime_Temp = material._MaterialInfo._EndTime_Temp,
                    _Sn = material._MaterialInfo._Sn,
                    _TestResult = material._MaterialInfo._TestResult,
                    _TestChannel = material._MaterialInfo._TestChannel,
                    _StartTime_Test = material._MaterialInfo._StartTime_Test,
                    _EndTime_Test = material._MaterialInfo._EndTime_Test,
                    _UloadTrayName = material._MaterialInfo._UloadTrayName
                }
            };
        }

        /// <summary>
        /// 同步静态字段与缓存
        /// </summary>
        private void SyncStaticFieldsWithCache()
        {
            _LoadMaterialDestinationCache = MaterialCarryInfo._LoadMaterialDestination;
            _NozzleTakeTimeCache = MaterialCarryInfo._NozzleTakeTime;
        }

        /// <summary>
        /// 校验 DateTime 是否合法（Ticks 在有效范围内）
        /// </summary>
        private void ValidateDateTime(DateTime dateTime, string fieldName)
        {
            if (!IsValidTicks(dateTime.Ticks))
            {
                throw new ArgumentOutOfRangeException(
                    fieldName,
                    $"DateTime 字段 {fieldName} 的 Ticks 值（{dateTime.Ticks}）超出合法范围（{DateTime.MinValue.Ticks} - {DateTime.MaxValue.Ticks}）");
            }
        }
        /// <summary>
        /// 检查 Ticks 是否在合法范围内
        /// </summary>
        private bool IsValidTicks(long ticks)
        {
            return ticks >= DateTime.MinValue.Ticks && ticks <= DateTime.MaxValue.Ticks;
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_Disposed)
                return;

            // 清理临时文件
            if (File.Exists(_TempFilePath))
            {
                try
                {
                    File.Delete(_TempFilePath);
                }
                catch (IOException ex)
                {
                    File.AppendAllText($"{_MainFilePath}.dispose.log", $"清理临时文件失败: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\r\n{ex.Message}\r\n");
                }
            }
            _Disposed = true;
        }
        ~SafeMaterialStorage()
        {
            Dispose(false);
        }
    }

}
