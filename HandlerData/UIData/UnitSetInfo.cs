using System;

namespace HandlerData.UIData
{
    /// <summary>
    /// 单元设定信息类
    /// </summary>
    public class UnitSetInfo
    {
        public static string _FilePath = "D:\\HandlerData\\UnitSet\\UnitSetInfo.json";
        /// <summary>
        /// 上下料臂参数
        /// </summary>
        public LoadULoadArmInfo _LoadULoadArmInfo = new LoadULoadArmInfo();
        /// <summary>
        /// 测试臂参数
        /// </summary>
        public TestArmSetInfo _TestArmSetInfo = new TestArmSetInfo();
        /// <summary>
        /// 料盘传送参数
        /// </summary>
        public TrayConveyInfo _TrayConveyInfo = new TrayConveyInfo();
        /// <summary>
        /// 进出盘参数
        /// </summary>
        public InOutTrayInfo _InOutTrayInfo = new InOutTrayInfo();
        /// <summary>
        /// 搬运小车参数
        /// </summary>
        public CarryCarInfo _CarryCarInfo = new CarryCarInfo();
    }

    #region 单元设定 上下料臂参数
    /// <summary>
    /// 上下料臂的参数
    /// </summary>
    public class LoadULoadArmInfo
    {
        public ArmInfo _LoadArmInfo { get; set; }  = new ArmInfo();
        public ArmInfo _ULoadArmInfo { get; set; } = new ArmInfo();
    }
   
    /// <summary>
    /// 上下料臂单个参数定义类
    /// </summary>
    public class ArmInfo
    {
        /// <summary>
        /// 自动跳过
        /// </summary>
        public bool _AutoSkip { get; set; } = false;
        /// <summary>
        /// 取料失败跳过次数
        /// </summary>
        public int _TakeFailSkipNum { get; set; }
        /// <summary>
        /// 取料失败重试次数
        /// </summary>
        public int _TakeTrayNum { get; set; }
        /// <summary>
        /// 取料叠加深度
        /// </summary>
        public double _TakeStackThem { get; set; }
        /// <summary>
        /// 放料后检查真空
        /// </summary>
        public bool _PutCheckVacuum { get; set; }
        /// <summary>
        /// 真空检查时间
        /// </summary>
        public double _VacuumCheckTime { get; set; }
        /// <summary>
        /// 真空释放时间
        /// </summary>
        public double _VacuumReleaseTime { get; set; }
        /// <summary>
        /// 真空吸取超时时间
        /// </summary>
        public double _VacuumTakeTimeout { get; set; }
        /// <summary>
        /// 机械臂稳定时间
        /// </summary>
        public double _ArmStableTime { get; set; }
        /// <summary>
        /// 丢料检查时间
        /// </summary>
        public double _lostCheckTime { get; set; }
        /// <summary>
        /// 吸头自动归零间隔
        /// </summary>
        public double _NozzleAutoZeroInterval { get; set; }

        /// <summary>
        /// 当前IC间隔
        /// </summary>
        public int _CurICInterval { get; set; }

        public bool _TwoSpeedCache { get; set; }

        public double _Speed { get; set; }
        public double _AccDec { get; set; }
        public double _Height { get; set; }
        /// <summary>
        /// 仅上料盘有效
        /// </summary>
        public bool _OnlyLoadValid { get; set; }
        /// <summary>
        /// 丢料后继续取料
        /// </summary>
        public bool _LostContinueTake { get; set; }
    }

    #endregion

    #region 单元设定 测试臂设定参数
    public class TestArmSetInfo
    {

        /// <summary>
        /// 真空检查时间
        /// </summary>
        public double _VacuumCheckTime { get; set; }
        /// <summary>
        /// 真空释放时间
        /// </summary>
        public double _VacuumReleaseTime { get; set; }
        /// <summary>
        /// 真空吸取超时时间
        /// </summary>
        public double _VacuumTakeTimeout { get; set; }
        /// <summary>
        /// 机械臂稳定时间
        /// </summary>
        public double _ArmStableTime { get; set; }

        /// <summary>
        /// 丢料检查时间
        /// </summary>
        public double _lostCheckTime { get; set; }
        /// <summary>
        /// 放料后检查真空
        /// </summary>
        public bool _PutCheckVacuum { get; set; }

        /// <summary>
        /// 压力超限
        /// </summary>
        public double _ExcessivePressure { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        public double _Time { get; set; }
        /// <summary>
        /// 重测次数
        /// </summary>
        public int _RetestNUm { get; set; }
        /// <summary>
        /// 测试座真空偏移
        /// </summary>
        public double _TestSeatVacuumOffset { get; set; }
        /// <summary>
        /// 叠料传感器失效检查偏移
        /// </summary>
        public double _StackSenCheckOffset { get; set; }
        public bool _TestSeatVacuum_连续好品达到阀值 { get; set; }
        /// <summary>
        /// 测试通道检查
        /// </summary>
        public  bool _TestPassageCheck { get; set; }
        /// <summary>
        /// 测试座检查(传感器)
        /// </summary>
        public  bool _TestSeatCheck { get; set; }
        /// <summary>
        /// 放料后延时抬起
        /// </summary>
        public double _PutDelayedLift { get; set; }

    }





    #endregion

    #region 单元设定 料盘传送参数

    /// <summary>
    /// 料盘传送参数
    /// </summary>
    public class TrayConveyInfo 
    {
        /// <summary>
        /// 真空检查时间
        /// </summary>
        public double _VacuumCheckTime { get; set; }
        /// <summary>
        /// 真空释放时间
        /// </summary>
        public double _VacuumReleaseTime { get; set; }
        /// <summary>
        /// 真空吸取超时时间
        /// </summary>
        public double _VacuumTakeTimeout { get; set; }
    }

    #endregion

    #region 单元设定 进出盘参数

    public class InOutTrayInfo
    {

        /// <summary>
        /// 料盘进出超时时间
        /// </summary>
        public double _TrayInOutTimeout { get; set; }
        /// <summary>
        /// 料盘进出到位确认时间
        /// </summary>
        public double _TrayInOutPlaceTime { get; set; }
        /// <summary>
        /// 料盘进出接近时间
        /// </summary>
        public double _TrayInOutApproachTime { get; set; }
        /// <summary>
        /// 料盘锁定时间
        /// </summary>
        public double _TrayLockedTime { get; set; }
        /// <summary>
        /// 分盘气缸动作时间
        /// </summary>
        public double _SplitSenActionTime { get; set; }
        /// <summary>
        /// 顶盘气缸到位超时时间
        /// </summary>
        public double _TopSenPlaceTimeout { get; set; }
        /// <summary>
        /// 气缸动作失败重试次数
        /// </summary>
        public double _SenFailTryNum { get; set; }
        /// <summary>
        /// 隔离门打开时间
        /// </summary>
        public double _IsolationDoorOpenTime { get; set; }
        /// <summary>
        /// 料盘敲击次数
        /// </summary>
        public double _TrayKnockNum { get; set; }
        /// <summary>
        /// 料盘敲击时间
        /// </summary>
        public double _TrayKnockTime { get; set; }
        /// <summary>
        /// 预温盘敲击次数
        /// </summary>
        public double _TrayPreheatingKnockNum { get; set; }
        /// <summary>
        /// 预温盘敲击时间
        /// </summary>
        public double _TrayPreheatingKnockTime { get; set; }
        /// <summary>
        /// 芯片浮动检查
        /// </summary>
        public bool _ChipFloatCheck { get; set; } = false;
        /// <summary>
        /// 换盘方式
        /// </summary>
        public ChangeTrayType _TrayAuto1 { get; set; } = ChangeTrayType.Unknown;
        public ChangeTrayType _TrayAuto2 { get; set; } = ChangeTrayType.Unknown;
        public ChangeTrayType _TrayAuto3 { get; set; } = ChangeTrayType.Unknown;
        public ChangeTrayType _TrayAuto4 { get; set; } = ChangeTrayType.Unknown;

    }

    public enum ChangeTrayType
    {
        Unknown = -1,
        /// <summary>
        /// 手动
        /// </summary>
        Manual,
        /// <summary>
        /// 自动
        /// </summary>
        Auto
    }

    #endregion

    #region 搬运小车 参数

    public class CarryCarInfo
    {
        /// <summary>
        /// 进料小车参数
        /// </summary>
        public CarryCarSingleInfo _InCar { get; set; } = new CarryCarSingleInfo();
        /// <summary>
        /// 出料小车参数
        /// </summary>
        public CarryCarSingleInfo _OutCar { get; set; } = new CarryCarSingleInfo();
    }



    public class CarryCarSingleInfo
    {
        /// <summary>
        /// 震动小车
        /// </summary>
        public bool _ShakeCar { get; set; }
        /// <summary>
        /// 强制震动
        /// </summary>
        public bool _AlwaysShake { get; set; }
        /// <summary>
        /// 震动次数
        /// </summary>
        public int _ShakeNum { get; set; }
        /// <summary>
        /// 震动后等待
        /// </summary>
        public double _AftShakeWaitTime { get; set; }
        /// <summary>
        /// X方向检查
        /// </summary>
        public bool _XDirCheck { get; set; }
        /// <summary>
        /// Y方向检查
        /// </summary>
        public bool _YDirCheck { get; set; }
        /// <summary>
        /// 垂直方向检查
        /// </summary>
        public bool _VerticalDirCheck { get; set; }

    }
    #endregion
}
