using HandlerData.FileOperation;
using HandlerLog;
using System;
using System.IO;
using System.Threading;

namespace HandlerData.UPHData
{
    public class YieldData
    {
        public static YieldData Instance => _instance;
        private static readonly YieldData _instance = new YieldData();
        private static readonly string _FilePath = @"D:\HandlerData\YieldData\Yield.json";
        private readonly object _lockObj = new object();
        private event Action DataChanged;

        #region 1. 私有字段（实际存储数据）
        /// <summary>
        /// 批次号
        /// </summary>
        public string _BatchNumber { get; set; } = "Unknown";
        /// <summary>
        /// 子批次号
        /// </summary>
        public string _SubBatchNumber { get; set; } = "Unknown";
        /// <summary>
        /// 客户
        /// </summary>
        public string _Customer { get; set; } = "Unknown";
        /// <summary>
        /// OK产品数量
        /// </summary>
        public int _OkProductCount { get; set; } = 0;
        /// <summary>
        /// NG产品数量
        /// </summary>
        public int _NgProductCount { get; set; } = 0;
        /// <summary>
        /// 生产总数
        /// </summary>
        public int _AllProductCount { get; set; } = 0;

        public double _YieldPercentage { 
            get 
            {
                return _AllProductCount == 0 ? 0 : Math.Round((double)_OkProductCount / _AllProductCount * 100, 2);
            }
        }
        /// <summary>
        /// 测试臂取料时间
        /// </summary>
        public DateTime _testTakeTime { get; set; } = DateTime.MinValue;
        /// <summary>
        /// 周期时间
        /// </summary>
        public double _CycleTime { get; set; } = 0;
        /// <summary>
        /// 物料在设备里面时间
        /// </summary>
        public double _IndexTime { get; set; } = 0;
        // 测试时间
        public double _TestTime { get; set; } = 0;
        // UPH（每小时产量）
        public double _UPH = 0;
        // 警告产品数量
        public int _WarnProductCount = 0;
        #endregion
       

        #region 3. 构造函数+初始化/保存逻辑
        private YieldData()
        {
            
        }
        /// <summary>
        /// 初始化数据 
        /// </summary>
        public void InitData()
        {
            try
            {
                string _FilePath = @"D:\HandlerData\YieldData\Yield.json";
                string directory = Path.GetDirectoryName(_FilePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                    HLog.Instance.WriteLog_Info($"YieldData 自动创建目录: {directory}");
                }
                if (File.Exists(_FilePath))
                {
                    YieldData loadedData = Common.NJsonUnserializer<YieldData>(_FilePath);
                    if (loadedData != null)
                    {
                        lock (_lockObj)
                        {
                            _BatchNumber = loadedData._BatchNumber;
                            _SubBatchNumber = loadedData._SubBatchNumber;
                            _Customer = loadedData._Customer;
                            _OkProductCount = loadedData._OkProductCount;
                            _NgProductCount = loadedData._NgProductCount;
                            _AllProductCount = loadedData._AllProductCount;
                            _testTakeTime = loadedData._testTakeTime;
                            _CycleTime = loadedData._CycleTime;
                            _IndexTime = loadedData._IndexTime;
                            _TestTime = loadedData._TestTime;
                            _UPH = loadedData._UPH;
                            _WarnProductCount = loadedData._WarnProductCount;
                        }
                        OnPropertyChanged();
                        HLog.Instance.WriteLog_Info($"YieldData 从文件加载成功: {_FilePath}");
                    }
                }
                else
                {
                    HLog.Instance.WriteLog_Info($"YieldData 文件不存在，使用默认值: {_FilePath}");
                }
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLog_Error($"YieldData InitData 失败: {ex.Message}\n堆栈: {ex.StackTrace}");
            }
        }

        /// <summary>
        /// 保存数据到文件（内部调用，无需外部触发）
        /// </summary>
        private void SaveToFile()
        {
            try
            {
                lock (_lockObj)
                {
                    Common.NJsonSerializer(_FilePath, this);
                }
                HLog.Instance.WriteLog_Info($"YieldData 保存到文件成功: {_FilePath}");
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLog_Error($"YieldData SaveToFile 失败: {ex.Message}\n堆栈: {ex.StackTrace}");
            }
        }
        #endregion

        #region 4. 业务方法（带事件触发）
        /// <summary>
        /// 增加OK产品计数
        /// </summary>
        public void AddOkProduct(int count = 1)
        {
            if (count <= 0) return; 

            lock (_lockObj)
            {
                _OkProductCount += count;
                _AllProductCount += count;
            }
            OnPropertyChanged();
        }

        /// <summary>
        /// 增加NG产品计数
        /// </summary>
        public void AddNgProduct(int count = 1)
        {
            if (count <= 0) return; 

            lock (_lockObj)
            {
                _NgProductCount += count;
                _AllProductCount += count;
            }
            OnPropertyChanged(); 
        }

        /// <summary>
        /// 设置测试臂取料时间
        /// </summary>
        public void SetTestTakeTime(DateTime time)
        {
            if (time == DateTime.MinValue) return; 

            lock (_lockObj)
            {
                if (_testTakeTime != DateTime.MinValue)
                {
                    TimeSpan timeDiff = time - _testTakeTime;
                    _CycleTime = Math.Round(timeDiff.TotalSeconds, 2);
                }
                _testTakeTime = time;
            }
            OnPropertyChanged(); 
        }

        /// <summary>
        /// 设置物料在设备时间
        /// </summary>
        public void SetIndexTime(DateTime start, DateTime end)
        {
            if (start == DateTime.MinValue || end == DateTime.MinValue || start > end) return;

            double newIndexTime = Math.Round((end - start).TotalSeconds, 2);
            this._IndexTime = newIndexTime; 
        }

        /// <summary>
        /// 设置测试时间
        /// </summary>
        public void SetTestTime(DateTime start, DateTime end)
        {
            if (start == DateTime.MinValue || end == DateTime.MinValue || start > end) return;

            double newTestTime = Math.Round((end - start).TotalSeconds, 2);
            this._TestTime = newTestTime; 
        }

        /// <summary>
        /// 重置所有计数和时间（保留批次号、客户等基础信息）
        /// </summary>
        public void ResetCounters()
        {
            lock (_lockObj)
            {
                _OkProductCount = 0;
                _NgProductCount = 0;
                _AllProductCount = 0;
                _testTakeTime = DateTime.MinValue;
                _CycleTime = 0;
                _IndexTime = 0;
                _TestTime = 0;
                _UPH = 0;
                _WarnProductCount = 0;
            }
            OnPropertyChanged(); 
        }

        /// <summary>
        /// 重置所有数据（包括批次号、客户等基础信息）
        /// </summary>
        public void ResetAllData()
        {
            lock (_lockObj)
            {
                _BatchNumber = "Unknown";
                _SubBatchNumber = "Unknown";
                _Customer = "Unknown";
                _OkProductCount = 0;
                _NgProductCount = 0;
                _AllProductCount = 0;
                _testTakeTime = DateTime.MinValue;
                _CycleTime = 0;
                _IndexTime = 0;
                _TestTime = 0;
                _UPH = 0;
                _WarnProductCount = 0;
            }
            OnPropertyChanged();
        }
        #endregion

        #region 5. 事件注册/触发逻辑
        /// <summary>
        /// 注册数据变化事件（外部调用，订阅属性变化）
        /// </summary>
        public void RegisterDataChangedEvent(Action action)
        {
            if (action == null) return;
            lock (_lockObj)
            {
                DataChanged += action; // 加锁避免多线程注册时的委托异常
            }
        }

        /// <summary>
        /// 注销数据变化事件
        /// </summary>
        public void UnregisterDataChangedEvent(Action action)
        {
            if (action == null) return;
            lock (_lockObj)
            {
                DataChanged -= action;
            }
        }

        /// <summary>
        /// 属性变化统一触发入口
        /// </summary>
        private void OnPropertyChanged()
        {
            try
            {
                Action handler = DataChanged; 
                handler?.Invoke();
                SaveToFile();
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLog_Error($"YieldData OnPropertyChanged 失败: {ex.Message}");
            }
        }
        #endregion
    }
}
