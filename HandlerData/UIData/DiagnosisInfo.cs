using System;

namespace HandlerData.UIData
{
    /// <summary>
    /// 维护配置信息类
    /// </summary>
    public class DiagnosisInfo
    {
        public static string _FilePath = "D:\\HandlerDataDiagnosisInfo\\DiagnosisInfo.json";
        /// <summary>
        /// 安全设定参数
        /// </summary>
        public SafetySettingsInfo _SafetySettingsInfo { get; set; } = new SafetySettingsInfo();
    }

    public class SafetySettingsInfo
    {
        /// <summary>
        /// 自动退出登录
        /// </summary>
        public double _AutoExitTime { get; set; }
        /// <summary>
        /// 慢速启动
        /// </summary>
        public double _SlowSpeedStart { get; set; }
        /// <summary>
        /// 慢速周期
        /// </summary>
        public double _SlowStartCycle { get; set; }
        /// <summary>
        /// 测试机提示
        /// </summary>
        public double _TestMachinePrompt { get; set; }
        /// <summary>
        /// 离子风清洁提示
        /// </summary>
        public double _IonWindCleanPrompt { get; set; }
        /// <summary>
        /// 开批检查
        /// </summary>
        public bool _ApprovalCheck { get; set; }
        /// <summary>
        /// 离子风检查
        /// </summary>
        public bool _IonWindCheck { get; set; }
        /// <summary>
        /// 开门自动关闭离子风
        /// </summary>
        public bool _OpenDoorCloseIonWind { get; set; }
        /// <summary>
        /// 检查加热盘
        /// </summary>
        public bool _CheckHeatPlate { get; set; }


    }


}
