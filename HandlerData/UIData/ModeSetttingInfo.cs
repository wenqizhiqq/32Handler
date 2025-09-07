using System;

namespace HandlerData.UIData
{
    /// <summary>
    /// 设定模式信息类
    /// </summary>
    public class ModeSettingInfo
    {
        public static string _FilePath = "D:\\HandlerData\\ModeSetting\\ModeSetting.json";

        /// <summary>
        /// 工作模式
        /// </summary>
        public WorkMode _WorkMode { get; set; } = WorkMode.Normal;
        /// <summary>
        /// 启用料的相关检查
        /// </summary>
        public bool _UseMaterialsCheck { get; set; }
        /// <summary>
        /// 启用料盘的相关检查
        /// </summary>
        public bool _UseMaterialsTrayCheck { get; set; }
        /// <summary>
        /// 随机生成
        /// </summary>
        public bool _RandomlyGenerated { get; set; }
        /// <summary>
        /// 测试时间
        /// </summary>
        public double _TestTime { get; set; }
        /// <summary>
        /// 良品率
        /// </summary>
        public double _YieldRate { get; set; }

    }

    public enum WorkMode
    {
        /// <summary>
        /// 正常模式  设备正常生产工作模式，该模式下正常的取放产品并从测试系统接收测试结果，根据测试结果对产品进行分类
        /// </summary>
        Normal = 0,
        /// <summary>
        /// 练习模式  设备正常取放产品，测试结果可选择从测试系统接收或者由程序自动随机生成
        /// </summary>
        Exercise,
        /// <summary>
        /// 空跑模式1 设备中放入料盘，不用放入产品，设备仿真取放产品进行运动，测试结果可选择从测试系统接收或者由程序自动随机生成
        /// </summary>
        Dry1,
        /// <summary>
        /// 空跑模式2 运行状态同空跑模式，只是料盘不更换，上料盘空后自动置满，下料盘满后自动置空
        /// </summary>
        Dry2,
        /// <summary>
        /// 清除模式  切换为该模式时，将不再执行测试动作，将设备内所有IC清出机器，适用于测试过程中测试机出现异常的情况
        /// </summary>
        Clear,
        /// <summary>
        /// 维护模式  切换为该模式时，“开始运行”按钮失效，设备将无法启动。
        /// </summary>
        Maintenance
    }

}
