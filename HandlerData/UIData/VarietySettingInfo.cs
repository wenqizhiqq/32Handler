
using System.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using HandlerData.FileOperation;
using System.Windows.Forms;

namespace HandlerData.UIData
{
    ///<summary>
    ///配方信息类
    /// </summary>
    public class VarietySettingInfo
    {
        /// <summary>
        /// 配方路径
        /// </summary>
        public static string _VarietySettingInfoPath { get; set; } = "D:\\HandlerData\\Variety\\";
        /// <summary>
        /// 配方名
        /// </summary>
        public static string _CurVarietySettingInfoName { get; set; }
        /// <summary>
        /// 测试模式参数
        /// </summary>
        public TestModeInfo _TestMode { get; set; } = new TestModeInfo();
        /// <summary>
        /// 测试臂参数
        /// </summary>
        public TestArmInfo _ArmInfo { get; set; } = new TestArmInfo();
        /// <summary>
        /// 料盘定义信息
        /// </summary>
        public TrayDefinitionInfo _trayDefinitionInfo { get; set; } = new TrayDefinitionInfo();
        /// <summary>
        /// 清洁盘
        /// </summary>
        public TestCleanInfo _TestCleanInfo { get; set; } = new TestCleanInfo();
        /// <summary>
        /// 温度参数
        /// </summary>
        public TempParamInfo _TempParamInfo { get; set; } = new TempParamInfo();
        /// <summary>
        /// Bin设定参数
        /// </summary>
        public BinSettingInfo _BinSettingInfo { get; set; } = new BinSettingInfo();

        public BinYieldCardControlInfo _BinYieldCardControlInfo { get; set; } = new BinYieldCardControlInfo();
    }

    #region 清洁盘参数 

    public class TestCleanInfo
    {
        /// <summary>
        /// 是否启用测试座清洁，true启用
        /// </summary>
        public bool _UseTestClean { get; set; }

        /// <summary>
        /// 测试座真空 0清洁前 1清洁后 2未知
        /// </summary>
        public short _TestVacuum { get; set; } = 2;
        /// <summary>
        /// t条件
        /// </summary>
        public TestCleanInfo_Conditions _Conditions = new TestCleanInfo_Conditions();
        /// <summary>
        /// 清洁片
        /// </summary>
        public TestCleanInfo_CleanSheep _CleanSheep = new TestCleanInfo_CleanSheep();
        /// <summary>
        /// 接触参数
        /// </summary>
        public TestCleanInfo_ContactParameters _ContactParameters = new TestCleanInfo_ContactParameters();
        /// <summary>
        ///  测试臂高度调整
        /// </summary>
        public TestCleanInfo_TestHeight _TestHeight = new TestCleanInfo_TestHeight();
        /// <summary>
        /// 速度
        /// </summary>
        public TestCleanInfo_Speed _Speed = new TestCleanInfo_Speed();
        /// <summary>
        /// 清洁盘参数
        /// </summary>
        public TrayTypeInfo _CleanTrayParam { get; set; } = new TrayTypeInfo();

    }
    /// <summary>
    /// 条件
    /// </summary>
    public class TestCleanInfo_Conditions
    {
        /// <summary>
        /// 初始开始
        /// </summary>
        public bool _InitialStart { get; set; }
        /// <summary>
        /// 复测初始开始
        /// </summary>
        public bool _RetestInitialStart { get; set; }
        /// <summary>
        /// 结束
        /// </summary>
        public bool _End { get; set; }
        /// <summary>
        /// 手动清洁
        /// </summary>
        public bool _ManualClean { get; set; }
        /// <summary>
        /// 测试座报警
        /// </summary>
        public bool _TestWarn { get; set; }
        /// <summary>
        /// 间隔
        /// </summary>
        public bool _Interval { get; set; }
        /// <summary>
        /// 检测次数
        /// </summary>
        public int _IntervalNum { get; set; }
        /// <summary>
        /// 计数
        /// </summary>
        public int _Count { get; set; }


    }
    /// <summary>
    /// 清洁片
    /// </summary>
    public class TestCleanInfo_CleanSheep
    {
        /// <summary>
        /// 清洁片数量
        /// </summary>
        public int _CleanSheepNum { get; set; }
        /// <summary>
        /// 厚度差别
        /// </summary>
        public double _ThinkDiff { get; set; }
        /// <summary>
        /// 报警
        /// </summary>
        public int _WarnNum { get; set; }
        /// <summary>
        /// 计数
        /// </summary>
        public int _Count { get; set; }

    }
    /// <summary>
    /// 接触参数
    /// </summary>
    public class TestCleanInfo_ContactParameters
    {
        /// <summary>
        /// 接触模式
        /// </summary>
        public TestCleanInfo_ContactType _ContactType { get; set; }
        /// <summary>
        /// 接触时间
        /// </summary>
        public double _ContactTime { get; set; }
        /// <summary>
        /// 接触次数
        /// </summary>
        public double _ContactNum { get; set; }
        /// <summary>
        /// 落料高度
        /// </summary>
        public double _BlankingHeight { get; set; }
    }
    public enum TestCleanInfo_ContactType
    {
        Unknown = -1,
        直接接触,
        落料接触
    }

    /// <summary>
    /// 测试臂高度调整
    /// </summary>
    public class TestCleanInfo_TestHeight
    {
        /// <summary>
        /// 释放高度 A小车 0 
        /// </summary>
        public double[] _ReleaseHeight { get; set; } = new double[2];
        /// <summary>
        /// 吸取高度  A小车 0 
        /// </summary>
        public double[] _AbsorbHeight { get; set; } = new double[2];
        /// <summary>
        /// 测试座接触高度   A小车 0 
        /// </summary>
        public double[] _TestContactHeight { get; set; } = new double[2];

    }
    /// <summary>
    /// 速度
    /// </summary>
    public class TestCleanInfo_Speed
    {
        /// <summary>
        /// 上料臂速度
        /// </summary>
        public double _LoadarmSpeed { get; set; }
        /// <summary>
        /// 小车速度
        /// </summary>
        public double _CarSpeed { get; set; }
        /// <summary>
        /// 下料臂速度
        /// </summary>
        public double _ULoadarmSpeed { get; set; }
        /// <summary>
        /// 测试臂速度
        /// </summary>
        public double _TestarmSpeed { get; set; }

    }
    #endregion

    #region 料盘定义信息

    public class TrayDefinitionInfo
    {
        /// <summary>
        /// 自定义的三种料盘信息
        /// </summary>
        public TrayTypeInfo[] _TrayType = new TrayTypeInfo[3];
        /// <summary>
        /// 小车
        /// </summary>
        public CarInfo _CarInfo = new CarInfo();
        /// <summary>
        /// 加热制冷面板
        /// </summary>
        public TrayTypeInfo _HeatRefrigeraPanel { get; set; } = new TrayTypeInfo();
        /// <summary>
        /// 料盘定义编号对应盘： 0上料料盘 1空盘 2AUTO1 3AUTO2 4AUTO3 5FIX1 6FIX2 7FIX3
        /// </summary>
        public TraySetting[] _TraySetting { get; set; } = new TraySetting[8];
        #region 外部获取使用
        public TraySetting _LoadTray => _TraySetting[0];
        public TraySetting _EmptyTray => _TraySetting[1];
        public TraySetting _Auto1Tray => _TraySetting[2];
        public TraySetting _Auto2Tray => _TraySetting[3];
        public TraySetting _Auto3Tray => _TraySetting[4];
        public TraySetting _Fix1Tray => _TraySetting[5];
        public TraySetting _Fix2Tray => _TraySetting[6];
        public TraySetting _Fix3Tray => _TraySetting[7];
        #endregion
        /// <summary>
        /// 上下料旋转信息
        /// </summary>
        public RotationInfo _RotationInfo { get; set; } = new RotationInfo();
        public TrayDefinitionInfo()
        {
            for (int i = 0; i < _TrayType.Length; i++)
            {
                _TrayType[i] = new TrayTypeInfo();
            }

            for (int i = 0;i< _TraySetting.Length;i++)
            {
                _TraySetting[i] = new TraySetting();
            }
        }
    }
    /// <summary>
    /// 上下料旋转
    /// </summary>
    public class RotationInfo
    {
        /// <summary>
        /// 上料旋转
        /// </summary>
        public RotationType _LoadRotation { get; set; } = RotationType.Rot0;
        /// <summary>
        /// 下料旋转
        /// </summary>
        public RotationType _ULoadRotation { get; set; } = RotationType.Rot0;

    }
    /// <summary>
    /// 旋转载台  旋转类型
    /// </summary>
    public enum RotationType
    {
        /// <summary>
        /// 旋转0度  也就是禁用旋转
        /// </summary>
        Rot0 = 0,
        /// <summary>
        /// 正向90
        /// </summary>
        Rot90,
        /// <summary>
        /// 反向90
        /// </summary>
        Rotm90,
        /// <summary>
        /// 正向180
        /// </summary>
        Rot180
    }


    /// <summary>
    /// 自定义料盘信息
    /// </summary>
    public class TraySetting
    {
        /// <summary>
        /// 料盘名字
        /// </summary>
        public string _TrayName { get; set; }
        /// <summary>
        /// 料盘类型索引
        /// </summary>
        public ushort _TrayType { get; set; } = 0;
        /// <summary>
        /// 取放料方式
        /// </summary>
        public TakeMaterialsType _TakeType { get; set; } = TakeMaterialsType.Optimal;

        public TrayTypeInfo _TrayTypeInfo { get; set; } = new TrayTypeInfo();
    }
    /// <summary>
    /// 取放料方式
    /// </summary>
    public enum TakeMaterialsType
    {
       
        /// <summary>
        /// 最优取料
        /// </summary>
        Optimal = 0,
        /// <summary>
        /// 按行
        /// </summary>
        Row,
        /// <summary>
        /// 单个
        /// </summary>
        Single
    }

    /// <summary>
    /// 小车信息
    /// </summary>
    public class CarInfo
    {
        /// <summary>
        /// 小车行间距
        /// </summary>
        public double _XOffset { get; set; }
        /// <summary>
        /// 小车列间距
        /// </summary>
        public double _YOffset { get; set; }
        /// <summary>
        /// 小车A(0) B(1) X(0) Y(1)中心偏移
        /// </summary>
        public double[,] _Car_AB_XY_中心偏移 { get; set; } = new double[2, 2];
    }

    /// <summary>
    /// 自定义三种料盘信息
    /// </summary>
    public class TrayTypeInfo
    {
        /// <summary>
        /// 定义的料盘名称
        /// </summary>
        public string _TrayTypeName { get; set; }
        /// <summary>
        /// 料盘的行数
        /// </summary>
        public short _TrayRow { get; set; }
        /// <summary>
        /// 脸盘的列数
        /// </summary>
        public short _TrayCol { get; set; }
        /// <summary>
        /// XY起点 0 X 1 Y
        /// </summary>
        public double[] _XYStartPos { get; set; } = new double[2];
        /// <summary>
        /// XY间距   0 X 间距
        /// </summary>
        public double[] _XYOffset { get; set; } = new double[2];

        public double[] _XY伸缩 { get; set; } = new double[2];
        /// <summary>
        /// 加热制冷启用面板  
        /// </summary>
        public bool[] _UsePanel { get; set; } = new bool[2];

        public bool AreEqual(TrayTypeInfo other)
        {
            if (other == null)
                return false;

            return _TrayTypeName == other._TrayTypeName &&
                   _TrayRow == other._TrayRow &&
                   _TrayCol == other._TrayCol &&
                   ArraysEqual(_XYStartPos, other._XYStartPos) &&
                   ArraysEqual(_XYOffset, other._XYOffset) &&
                   ArraysEqual(_XY伸缩, other._XY伸缩) &&
                   ArraysEqual(_UsePanel, other._UsePanel);
        }

        private bool ArraysEqual<T>(T[] a, T[] b)
        {
            if (a == null && b == null)
                return true;
            if (a == null || b == null)
                return false;

            if (a.Length != b.Length)
                return false;

            for (int i = 0; i < a.Length; i++)
            {
                if (!a[i].Equals(b[i]))
                    return false;
            }
            return true;
        }
    }

    #endregion

    #region 测试模式信息 

    public class TestModeInfo
    {
        public int _PicSleIndex  { get; set; }
        /// <summary>
        /// 小车行数
        /// </summary>
        public short _TestRow { get; set; }
        /// <summary>
        /// 小车列数
        /// </summary>
        public short _TestCol { get; set; }

        /// <summary>
        /// 行间距
        /// </summary>
        public double _RowOffset { get; set; }
        /// <summary>
        /// 列间距
        /// </summary>
        public double _ColOffset { get; set; }

        public TestModeInfo_UseCarType _UseCarType { get; set; }

        public bool[] _测试位检查 { get; set; } = new bool[4];

        public double _测试位检查_time { get; set; }
        public int _测试位检查_SensorNum { get; set; }

        public bool[] _浮动检查传感器 = new bool[8];

        public string[] _SiteData { get; set; } = new string[32];
        public string[] _FrontSiteData => _SiteData?.Take(_SiteData.Length / 2).ToArray() ?? Array.Empty<string>();
        public string[] _BackSiteData => _SiteData?.Skip(_SiteData.Length / 2).ToArray() ?? Array.Empty<string>();
        public TestModeInfo() { }
    }

    public enum TestModeInfo_UseCarType
    { 
        Unknown = -1,
        USETWO,
        USEFront,
        USEBack
    }


    #endregion

    #region 测试臂信息
    /// <summary>
    /// 测试臂
    /// </summary>
    public class TestArmInfo
    {
        /// <summary>
        /// 接触模式
        /// </summary>
        public TestArmInfo_ContactMode _ContactMode { get; set; } = TestArmInfo_ContactMode.直接接触;
        /// <summary>
        /// 真空模式
        /// </summary>
        public bool _VacuumMode { get; set; }
        /// <summary>
        /// 落料等待
        /// </summary>
        public double _BlankingWaiting { get; set; }
        /// <summary>
        /// 软接触速度
        /// </summary>
        public double _SoftContactSpeed { get; set; }
        public TestArmInfo_PosData _PosDataA { get; set; } = new TestArmInfo_PosData();
        public TestArmInfo_PosData _PosDataB { get; set; } = new TestArmInfo_PosData();
        /// <summary>
        /// 排除Shuttle
        /// </summary>
        public bool _ExclusionShuttle { get; set; }
        /// <summary>
        /// 校准偏移
        /// </summary>
        public double[] _CalibrationOffset { get; set; } = new double[2];
        
        /// <summary>
        /// 校准模式
        /// </summary>
        public TestArmInfo_TestMode _TestMode { get; set; } = TestArmInfo_TestMode.正常工作;

        /// <summary>
        /// 实验模式子项
        /// </summary>
        public TestArmInfo_实验模式 _ExperimentalMode { get; set; } = TestArmInfo_实验模式.重复;
        /// <summary>
        /// 是否从上料盘取料 true 是
        /// </summary>
        public bool _IsLoadTrayTake { get; set; } = false;

        /// <summary>
        /// IC尺寸X
        /// </summary>
        public double _IC尺寸X { get; set; }
        /// <summary>
        /// IC尺寸Y
        /// </summary>
        public double _IC尺寸Y { get; set; }
        /// <summary>
        /// Socket查真空接触数
        /// </summary>
        public bool  _UseSocket查真空接触数 { get; set; }
        /// <summary>
        /// _Socket查真空接触数
        /// </summary>
        public double _Socket查真空接触数 { get; set; }

        public double[] _管退力范围 { get; set; } = new double[2];

        public bool _大力模式 { get; set; } = false;

        public double _管腿力数量 { get; set; }
        public double _每管腿力 { get; set; }
        public double _单IC接触力 { get; set; }
        public double _补偿IC { get; set; }

        public double _接触力 { get; set; }

        public double _压缩缸直径 { get; set; }

        public bool _Use子缸压力 { get; set; }
        public double _子缸压力 { get; set; }

        public double _子压缩缸经 { get; set; }

        public double _测试座压力_PV { get; set; }
        public double _测试座压力_SV { get; set; }

        public TestArmInfo() { }
    }
    public class TestArmInfo_PosData
    {
        /// <summary>
        /// 测试臂吸取位 
        /// </summary>
        public double[] _AbsorptionSite { get; set; } = new double[2];

        /// <summary>
        /// 测试臂放料位 
        /// </summary>
        public double[] _DischargePosition { get; set; } = new double[2];
        /// <summary>
        /// 测试高度
        /// </summary>
        public  double _TestHeight { get; set; }
        /// <summary>
        /// 落料偏移
        /// </summary>
        public double _BlankingOffset { get; set;}
        /// <summary>
        /// 接触位
        /// </summary>
        public double[] _ContactPosition { get; set; } = new double[2];
        /// <summary>
        /// 最后校准值
        /// </summary>
        public double _FinalCalibrationValue { get; set; }
    }
    /// <summary>
    /// 测试下料方式
    /// </summary>
    public enum TestArmInfo_ContactMode
    {
        Unknown = -1,
        直接接触,
        落料接触,
        直接软接触,
        落料软接触
    }
    public enum TestArmInfo_TestMode
    {
        Unknown = -1,
        正常工作,
        自动校准模式,
        实验模式
    }

    public enum TestArmInfo_实验模式
    {
        Unknown = -1,
        重复,
        不测试,
        下压前确定
    }
    #endregion

    #region  温度参数
    public class TempParamInfo
    {
        /// <summary>
        /// 温度模式
        /// </summary>
        public TempType _TempType = TempType.Unknown;
        /// <summary>
        /// 高温
        /// </summary>
        public TempParamInf _HighTemp { get; set; } = new TempParamInf();
        /// <summary>
        /// 低温
        /// </summary>
        public TempParamInf _LowTemp { get; set; } = new TempParamInf();
        /// <summary>
        /// 常温
        /// </summary>
        public TempParamInf_Room _RoomTemp { get; set; } = new TempParamInf_Room();

    }
    /// <summary>
    /// 高低温参数
    /// </summary>
    public class TempParamInf
    {
        /// <summary>
        /// 温度上限
        /// </summary>
        public double _TempUpLimit { get; set; }
        /// <summary>
        /// 温度下限
        /// </summary>
        public  double _TempLowerLimit { get; set; }
        /// <summary>
        /// 温度补偿
        /// </summary>
        public double _TemOffset { get; set; }
        /// <summary>
        /// 初始超时
        /// </summary>
        public double _InitTimeout { get; set; }
        /// <summary>
        /// 超时限制
        /// </summary>
        public double _TimeoutLimit { get; set; }
        /// <summary>
        /// 下次报警延时
        /// </summary>
        public double _NextAlarmDelay { get; set; }
        /// <summary>
        /// 加热时间
        /// </summary>
        public double _HeatingTime { get; set; }
        /// <summary>
        /// 卡料时间
        /// </summary>
        public double _StuckTime { get; set; }
        /// <summary>
        /// 卡料加热时间
        /// </summary>
        public double _StuckHeatingTime { get; set; }
        /// <summary>
        /// 初始等待时间
        /// </summary>
        public double _InitialWaitingTime { get; set; }
        /// <summary>
        /// 取料等待时间
        /// </summary>
        public double _TakeWaitingTime { get; set; }
        /// <summary>
        /// 小车加热关闭
        /// </summary>
        public  bool _CarHeatingOff { get; set; }
        /// <summary>
        /// 测试位加热器打开
        /// </summary>
        public  bool _TestHeatingOPen { get; set; }
        /// <summary>
        /// 离子风自动
        /// </summary>
        public  bool _IonWindAutomatic { get; set; }
        /// <summary>
        /// 热风吹气
        /// </summary>
        public  bool _HotAirBlowing { get; set; }
        /// <summary>
        /// 使能关闭停止通道
        /// </summary>
        public  bool _EnableCloseStopChannel { get; set; }
        /// <summary>
        /// 上料臂卡料返回预热盘
        /// </summary>
        public bool _LoadArmStuckGoPreTray { get; set; }
        /// <summary>
        /// 接触加热时间
        /// </summary>
        public double _ContactHeatTime { get; set; }
        /// <summary>
        /// 空闲
        /// </summary>
        public double _IdleTime { get; set; }
        /// <summary>
        /// 通道停止
        /// </summary>
        public bool _ChannelStop { get; set; }
        /// <summary>
        /// 段开所有
        /// </summary>
        public bool _DisEverything { get; set; }
        /// <summary>
        /// 吹气
        /// </summary>
        public bool _AirBlowing { get; set; }
        /// <summary>
        /// 吹气时间
        /// </summary>
        public double _AirBlowingTime { get; set; }
    }

    /// <summary>
    /// 常温参数
    /// </summary>
    public class TempParamInf_Room
    {
        /// <summary>
        /// 常温检查
        /// </summary>
        public bool _RoomTemCheck { get; set; }

        /// <summary>
        /// 温度上限
        /// </summary>
        public double _TempUpLimit { get; set; }
        /// <summary>
        /// 温度下限
        /// </summary>
        public double _TempLowerLimit { get; set; }

        /// <summary>
        /// 初始超时
        /// </summary>
        public double _InitTimeout { get; set; }
        /// <summary>
        /// 下次报警延时
        /// </summary>
        public double _NextAlarmDelay { get; set; }
        /// <summary>
        /// 吹气
        /// </summary>
        public bool _AirBlowing { get; set; }
        /// <summary>
        /// 吹气时间
        /// </summary>
        public double _AirBlowingTime { get; set; }
    }

    /// <summary>
    /// 温度类型
    /// </summary>
    public enum TempType 
    { 
        Unknown = -1,
        /// <summary>
        /// 高温
        /// </summary>
        HighTemp,
        /// <summary>
        /// 低温
        /// </summary>
        LowTemp,
        /// <summary>
        /// 常温
        /// </summary>
        RoomTemp

    }
    #endregion

    #region Bin设定参数
    public class BinSettingInfo
    {
        public short _PassBinNo { get; set; }
        public short _OpenBinNo { get; set; }
        public bool _Retest { get; set; } = false;
        /// <summary>
        /// 在线
        /// </summary>
        public List<BinSettingGridInfo> _OnLineInfo { get; set; } = new List<BinSettingGridInfo> ();
        /// <summary>
        /// 在线复测
        /// </summary>
        public List<BinSettingGridInfo> _OnLineReTestInfo { get; set; } = new List<BinSettingGridInfo> ();
        /// <summary>
        /// 离线
        /// </summary>
        public List<BinSettingGridInfo> _OffLineInfo { get; set; } = new List<BinSettingGridInfo> ();

        /// <summary>
        /// 静态方法：获取指定行和列的值，并返回对应类型
        /// </summary>
        /// <param name="rowIndex">行索引（0-19，共20行）</param>
        /// <param name="columnIndex">列索引（1-20，对应"NT"到"ER"）</param>
        /// <param name="value">输出参数：获取到的值（前8行返回bool，第13行返回RGB字符串，其他行返回普通字符串）</param>
        /// <returns>是否成功获取值（参数无效/数据不存在时返回false）</returns>
        public static bool TryGetValue(List<BinSettingGridInfo> info, int rowIndex, int columnIndex, out object value)
        {
            value = null;
            if (info == null)
            {
                return false;
            }
            List<BinSettingGridInfo> binSettingList = info;
            if (binSettingList == null || binSettingList.Count == 0)
            {
                return false;
            }
            if (rowIndex < 0 || rowIndex >= 20)
            {
                return false;
            }
            if (columnIndex < 1 || columnIndex >= BinSettingGridInfo._ColumnHeaders.Length)
            {
                return false;
            }
            var targetRow = binSettingList.FirstOrDefault(row => row.RowIndex == rowIndex);
            if (targetRow == null)
            {
                return false;
            }
            if (targetRow.ColumnData == null)
            {
                return false;
            }
            string columnHeader = BinSettingGridInfo._ColumnHeaders[columnIndex];
            if (!targetRow.ColumnData.TryGetValue(columnHeader, out object rawValue))
            {
                return false;
            }
            switch (rowIndex)
            {
                case int r when r >= 0 && r <= 7:
                    if (rawValue is bool boolValue)
                    {
                        value = boolValue;
                    }
                    else if (bool.TryParse(rawValue?.ToString(), out bool parsedBool))
                    {
                        value = parsedBool;
                    }
                    else
                    {
                        value = false;
                    }
                    break;

                case 13:
                    value = rawValue?.ToString() ?? string.Empty;
                    break;

                default:
                    value = rawValue?.ToString() ?? string.Empty;
                    break;
            }
            return true;
        }

        /// <summary>
        ///  根据测试结果判断是否属于次品
        /// </summary>
        /// <param name="info"></param>
        /// <param name="testResult"></param>
        /// <returns> -1 失败  0 OK 1 NG</returns>
        public static short CheckIsNGProduct(List<BinSettingGridInfo> info, string testResult)
        {
            if (info == null) return -1;
            short colnum = -1;
            for (short col = 0; col < BinSettingGridInfo._ColumnHeaders.Length; col++)
            {
                if (testResult == BinSettingGridInfo._ColumnHeaders[col])
                {
                    colnum = col;
                    break;
                }
            }
            if (colnum != -1)
            {
                if (TryGetValue(info, 6, colnum, out object value))
                {
                    if ((bool)value == true)
                    {
                        return 1;//NG打勾
                    }
                    else
                    {
                        return 0;//OK
                    }
                }
            }

            return -1;
        }

        public static string[] GetOkTestResult(List<BinSettingGridInfo> info)
        {
            string[] strings = new string[BinSettingGridInfo._ColumnHeaders.Length];
            short index = 0;
            for (int col = 0; col < BinSettingGridInfo._ColumnHeaders.Length; col++)
            {
                if (TryGetValue(info, 6, col, out object value))
                {
                    if ((bool)value == false)
                    {
                        strings[index] = BinSettingGridInfo._ColumnHeaders[col];
                        index++;
                    }
                }
            }
            return strings;

        }
        public static short GetColNumByTestResult(string str)
        {
            for (short col = 0; col < BinSettingGridInfo._ColumnHeaders.Length; col++)
            {
                if (BinSettingGridInfo._ColumnHeaders[col] == str)
                {
                    return col;
                }
            }
            return -1;
        }
    }



    public class BinSettingGridInfo
    {
        public int RowIndex { get; set; }
        public string RowName { get; set; }
        public Dictionary<string, object> ColumnData { get; set; } // 键为列标题，值为单元格数据
        //                行名               列名     值
        public Dictionary<string, Dictionary<string, object>> _BinSetData;

        public static readonly string[] _ColumnHeaders = {
            " ", "NT", "0", "1", "2", "3", "4", "5", "6", "7",
            "8", "9", "10", "11", "12", "13", "14", "15", "16", "NG", "ER"
        };
        private static readonly string[] _RowHeaders = {
            "连续次品", "连续好品", "复测", "良率报警1", "良率报警2",
            "良率报警3", "次品", "旋转台", "未使用", "Bin F%",
            "Bin数量", "测试座Bin%差别", "测试臂Bin%差别", "Bin颜色",
            "自动盘1", "自动盘2", "自动盘3", "固定盘1", "固定盘2", "固定盘3"
        };


        /// <summary>
        /// 通过行名和列名从BinSetData中获取对应的值
        /// </summary>
        /// <param name="rowName">行名</param>
        /// <param name="columnName">列名</param>
        /// <returns>对应的值，如果不存在则返回null</returns>
        public object GetValueByRowAndColumn(string rowName, string columnName)
        {
            if (_BinSetData.TryGetValue(rowName, out var columnData))
            {
                if (columnData.TryGetValue(columnName, out var value))
                {
                    return value;
                }
            }
            return null;
        }

    }

    #endregion

    #region Bin良率卡控参数
    public class BinYieldCardControlInfo
    {
        #region 连续好品
        /// <summary>
        /// 测试头阀值-连续次品
        /// </summary>
        public ushort _TestHeadThreshold_ConDefPro { get; set; } = 0;
        public ushort _TestHeadThreshold_ConDefPro_ReCheck { get; set; } = 0;
        /// <summary>
        /// 测试座阀值-连续次品
        /// </summary>
        public ushort _TestSeatThreshold_ConDefPro { get; set; } = 0;
        public ushort _TestSeatThreshold_ConDefPro_ReCheck { get; set; } = 0;
        #endregion

        #region 良品率
        /// <summary>
        /// IC数量/低良率 - 良品率
        /// </summary>
        public ushort _ICCount_LowYield_YieldRate { get; set; } = 0;
        public ushort _ICCount_LowYield_YieldRate_ReCheck { get; set; } = 0;
        /// <summary>
        /// 阀值/低良率 - 良品率
        /// </summary>
        public ushort _Threshold_LowYield_YieldRate { get; set; } = 0;
        public ushort _Threshold_LowYield_YieldRate_ReCheck { get; set; } = 0;
        /// <summary>
        /// IC数量/高良率 - 良品率
        /// </summary>
        public ushort _ICCount_HighYield_YieldRate { get; set; } = 0;
        public ushort _ICCount_HighYield_YieldRate_ReCheck { get; set; } = 0;
        /// <summary>
        /// 阀值/高良率 - 良品率
        /// </summary>
        public ushort _Threshold_HighYield_YieldRate { get; set; } = 0;
        public ushort _Threshold_HighYield_YieldRate_ReCheck { get; set; } = 0;
        #endregion

        #region 次品率
        /// <summary>
        /// IC数量 - 次品率
        /// </summary>
        public ushort _ICCount_DefProRate { get; set; } = 0;
        public ushort _ICCount_DefProRate_ReCheck { get; set; } = 0;
        /// <summary>
        /// F1阀值 - 次品率
        /// </summary>
        public ushort _F1Threshold_DefProRate { get; set; } = 0;
        public ushort _F1Threshold_DefProRate_ReCheck { get; set; } = 0;
        /// <summary>
        /// F2阀值 - 次品率
        /// </summary>
        public ushort _F2Threshold_DefProRate { get; set; } = 0;
        public ushort _F2Threshold_DefProRate_ReCheck { get; set; } = 0;
        /// <summary>
        /// F3阀值 - 次品率
        /// </summary>
        public ushort _F3Threshold_DefProRate { get; set; } = 0;
        public ushort _F3Threshold_DefProRate_ReCheck { get; set; } = 0;
        #endregion

        #region Bin%差别
        /// <summary>
        /// IC数量（测试座） - Bin%差别
        /// </summary>
        public ushort _ICCountTestSeat_BinDiff { get; set; } = 0;
        public ushort _ICCountTestSeat_BinDiff_ReCheck { get; set; } = 0;
        /// <summary>
        /// IC数量（测试臂） - Bin%差别
        /// </summary>
        public ushort _ICCountTestArm_BinDiff { get; set; } = 0;
        public ushort _ICCountTestArm_BinDiff_ReCheck { get; set; } = 0;
        #endregion

        #region 连续好品
        /// <summary>
        /// 测试头阀值-连续好品
        /// </summary>
        public ushort _TestHeadThreshold_ConGoodPro { get; set; } = 0;
        public ushort _TestHeadThreshold_ConGoodPro_ReCheck { get; set; } = 0;
        /// <summary>
        /// 测试座阀值-连续好品
        /// </summary>
        public ushort _TestSeatThreshold_ConGoodPro { get; set; } = 0;
        public ushort _TestSeatThreshold_ConGoodPro_ReCheck { get; set; } = 0;
        #endregion

        #region 最低良率/位
        /// <summary>
        /// IC数量 - 最低良率/位
        /// </summary>
        public ushort _ICCount_MinYieldRate { get; set; } = 0;
        public ushort _ICCount_MinYieldRate_ReCheck { get; set; } = 0;
        /// <summary>
        /// 阀值 - 最低良率/位
        /// </summary>
        public ushort _Threshold_MinYieldRate { get; set; } = 0;
        public ushort _Threshold_MinYieldRate_ReCheck { get; set; } = 0;
        #endregion

        #region 良率差别
        /// <summary>
        /// IC数量(测试座)  - 良率差别
        /// </summary>
        public ushort _ICCountTestSeat_YieldRateDiff { get; set; } = 0;
        public ushort _ICCountTestSeat_YieldRateDiff_ReCheck { get; set; } = 0;
        /// <summary>
        /// 阀值(测试座)  - 良率差别
        /// </summary>
        public ushort _ThresholdTestSeat_YieldRateDiff { get; set; } = 0;
        public ushort _ThresholdTestSeat_YieldRateDiff_ReCheck { get; set; } = 0;

        /// <summary>
        /// IC数量(测试臂)  - 良率差别
        /// </summary>
        public ushort _ICCountTestArm_YieldRateDiff { get; set; } = 0;
        public ushort _ICCountTestArm_YieldRateDiff_ReCheck { get; set; } = 0;
        /// <summary>
        /// 阀值(测试臂)  - 良率差别
        /// </summary>
        public ushort _ThresholdTestArm_YieldRateDiff { get; set; } = 0;
        public ushort _ThresholdTestArm_YieldRateDiff_ReCheck { get; set; } = 0;
        #endregion

        #region Bin F%
        /// <summary>
        /// IC数量 - Bin F%
        /// </summary>
        public ushort _ICCount_BinF { get; set; }
        public ushort _ICCount_BinF_ReCheck { get; set; }
        #endregion

        public BinYieldCardControlInfo() { }
    }

    #endregion
}
