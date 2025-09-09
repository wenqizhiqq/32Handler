using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Hanlder.Common.Configs
{
    public class ConfigsManager
    {
        public static readonly string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "INIConfigs");
        #region  点位_PLC配置关系表 
        public static string _ConfigSection = "StatisticsData";
        /// <summary>
        /// ini配置中key
        /// </summary> 
        public static string pointFilePath = Path.Combine(path, "Home_Statistics.ini");
        #endregion

        #region 颜色存储
        public static string _ColorPath = Path.Combine(path, "SelectedColor.ini");
        public static string _ColorIniSection = "ColorSettings";
        public static string _ColorIniKey = "SelectedColor";

        public static string _BinPath = Path.Combine((Path.Combine(path, "BinSettings")), "Bin.ini");
        public static string _BinKey = "BinData";
        #endregion

        #region GPIB测试接口
        public static string _ConfigGPIB_Section = "GPIBModel";
        public static string _GPIB_Model_Key = "GPIB_M1";
        public static string _GPIB_Resource_Key = "ResourceName";
        /// <summary>
        /// GPIB配置信息参数
        /// </summary>
        public static string _GPIB_FilePath = Path.Combine(path, "GPIB.ini");

        #endregion

        #region 配方信息地址
        public static  string _FileType = ".json";
        /// <summary>
        /// 配方路径
        /// </summary>
        public static string _VarietySettingInfoPath { get; set; } =  Path.Combine(Path.Combine(path, "HandlerData"), "Variety"); // "D:\\HandlerData\\Variety\\";
        #endregion

        #region 速度信息  
        public static string speedFilePath = Path.Combine((Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "INIConfigs", "Speeds")), "Speed.ini");
        public static string speedKey = "SpeedData";
        #endregion

        /// <summary>
        /// 计数器清零
        /// </summary>
        public static string clearCounterFilePath = Path.Combine((Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "INIConfigs", "CleaerCounter")), "CleaerCounter.ini");
    }
}
