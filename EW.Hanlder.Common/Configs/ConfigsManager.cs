using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Hanlder.Common.Configs
{
    public  class ConfigsManager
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
    }
}
