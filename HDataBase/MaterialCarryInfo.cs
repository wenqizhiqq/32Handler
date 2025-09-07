using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace HandlerDB
{
    /// <summary>
    /// 物料携带信息类  进料-出料 
    /// </summary>
    [Serializable]
    public class MaterialCarryInfo
    {
        /// <summary>
        /// 上料 物料去向
        /// </summary>
        public static LoadMaterialDestination _LoadMaterialDestination { get; set; } = LoadMaterialDestination.Unknown;
        /// <summary>
        /// 下料 物料去向
        /// </summary>
        public static ULoadMaterialDestination _ULoadMaterialDestination { get; set; } = ULoadMaterialDestination.Unknown;
        /// <summary>
        /// 吸嘴吸取物料的时间
        /// </summary>
        public static DateTime _NozzleTakeTime = DateTime.MinValue;
        /// <summary>
        /// 每个物料一个编号，唯一标识
        /// </summary>
        public string _Name { get; set; }
        /// <summary>
        /// 在上料盘的编号
        /// </summary>
        public short _InLoadTrayId { get; set; } = -1;
        /// <summary>
        /// 上料时间
        /// </summary>
        public DateTime _LoadTime { get; set; } = DateTime.MinValue;
        /// <summary>
        /// 下料时间
        /// </summary>
        public DateTime _ULoadTime { get; set; } = DateTime.MinValue;
        /// <summary>
        /// 批次号 没啥用
        /// </summary>
        public string _BatchNumber { get; set; } = "Unknown";
        /// <summary>
        /// 子批次号 没啥用
        /// </summary>
        public string _SubBatchNumber { get; set; } = "Unknown";
        /// <summary>
        /// 客户 没啥用
        /// </summary>
        public string _Customer { get; set; } = "Unknown";
        /// <summary>
        /// 在哪个温度盘加的热
        /// </summary>
        public string _TempTrayName { get; set; } = "Unknown";
        /// <summary>
        /// 加热开始时间
        /// </summary>
        public DateTime _StartTime_Temp { get; set; } = DateTime.MinValue;
        /// <summary>
        /// 加热结束时间
        /// </summary>
        public DateTime _EndTime_Temp { get; set; } = DateTime.MinValue;
        /// <summary>
        /// 物料的SN
        /// </summary>
        public string _Sn { get; set; } = "Unknown";
        /// <summary>
        /// 测试结果
        /// </summary>
        public string _TestResult { get; set; } = "Unknown";
        /// <summary>
        /// 测试通道
        /// </summary>
        public string _TestChannel { get; set; } = "Unknown";
        /// <summary>
        /// 测试开始时间
        /// </summary>
        public DateTime _StartTime_Test { get; set; } = DateTime.MinValue;
        /// <summary>
        /// 测试结束时间
        /// </summary>
        public DateTime _EndTime_Test { get; set; } = DateTime.MinValue;
        /// <summary>
        /// 下料料盘名称
        /// </summary>
        public string _UloadTrayName { get; set; } = "Unknown";

        public MaterialCarryInfo()
        {
            _Name = GenerateUnique();
        }
        /// <summary>
        /// 保证名字唯一
        /// </summary>
        /// <returns></returns>
        private string GenerateUnique()
        {
            using (var sha256 = SHA256.Create())
            {
                string uniqueData = Guid.NewGuid().ToString() + DateTime.UtcNow.Ticks.ToString();
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(uniqueData));

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < 4; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }

    /// <summary>
    /// 上料吸嘴物料目标位置枚举
    /// </summary>
    public enum LoadMaterialDestination
    {
        /// <summary>
        /// 缺陷检测
        /// </summary>
        DefectDetectionStation,
        /// <summary>
        /// 旋转模组
        /// </summary>
        RotationModule,
        /// <summary>
        /// 温度盘1
        /// </summary>
        TemperatureTray1,
        /// <summary>
        /// 温度盘2
        /// </summary>
        TemperatureTray2,
        /// <summary>
        /// 前上料小车
        /// </summary>
        FrontLoadCart,
        /// <summary>
        /// 后上料小车
        /// </summary>
        BackLoadCart,
        /// <summary>
        /// 未知位置
        /// </summary>
        Unknown
    }
    /// <summary>
    /// 下料吸嘴物料目标位置枚举
    /// </summary>
    public enum ULoadMaterialDestination
    {
        /// <summary>
        /// 旋转模组
        /// </summary>
        RotationModule = 0,
        /// <summary>
        /// 下料盘
        /// </summary>
        UloadTray,
        /// <summary>
        /// 未知位置
        /// </summary>
        Unknown
    }
}