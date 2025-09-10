using EW.Hanlder.Common.EventHands;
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

        private static readonly Lazy<ConfigsManager> _instance = new Lazy<ConfigsManager>(() => new ConfigsManager());
        public static ConfigsManager Instance => _instance.Value;

        public ConfigsManager()
        {   



            //var _FilePath = IniConfigHelper.Instance.ReadValue(ConfigsManager._LogSavePath, ConfigsManager._Parameter_Section, ConfigsManager._Parameter_Key);
            //if (string.IsNullOrWhiteSpace(_FilePath))
            //{
            //    _FilePath = Path.Combine("D:\\EW32Handler");
            //}
            //if (!File.Exists(_FilePath))
            //{
            //    // 如果目录不存在则创建
            //    var directory = Path.GetDirectoryName(_FilePath);
            //    if (!string.IsNullOrEmpty(directory))
            //    {
            //        Directory.CreateDirectory(directory);
            //    }
            //    // 创建空文件
            //    File.WriteAllText(_FilePath, "");
            //}

            //if (!File.Exists(_VarietySettingInfoPath))
            //{
            //    // 如果目录不存在则创建
            //    var directory = Path.GetDirectoryName(_VarietySettingInfoPath);
            //    if (!string.IsNullOrEmpty(directory))
            //    {
            //        Directory.CreateDirectory(directory);
            //    }
            //    // 创建空文件
            //    File.WriteAllText(_VarietySettingInfoPath, "");
            //}
        }

        public static readonly string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "INIConfigs");

        #region  点位_PLC配置关系表 
        public static  string _ConfigSection = "StatisticsData";
        /// <summary>
        /// ini配置中key
        /// </summary> 
        public static  string pointFilePath = Path.Combine(path, "Home_Statistics.ini");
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
        public static string _FileType = ".json";
        /// <summary>
        /// 配方路径
        /// </summary>
        public static string _VarietySettingInfoPath { get; set; } = Path.Combine(path,  "Variety"); // "D:\\HandlerData\\Variety\\";
        #endregion

        #region 速度信息  
        public static string speedFilePath = Path.Combine(path, "Speeds", "Speed.ini");
        public static string speedKey = "SpeedData";
        #endregion

        #region 计数器
        /// <summary>
        /// 计数器清零
        /// </summary>
        public static string clearCounterFilePath = Path.Combine(path, "CleaerCounter", "CleaerCounter.ini");
        #endregion

        #region 文件目录保存
        public static string _LogSavePath = Path.Combine(path, "ParameterSettings.ini");
        public static string _Parameter_Section = "LogFile";
        public static string _Parameter_Key = "HandlerTester";
        public static string _General_Key = "GeneralData"; 
        #endregion
    }
}
