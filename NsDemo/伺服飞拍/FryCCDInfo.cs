using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NsDemo.伺服飞拍
{
    public class FastComplare_Pos
    {
        /// <summary>
        /// 从站ID
        /// </summary>
        public int slaveID { get; set; }
        /// <summary>
        /// 位置比较目标值
        /// </summary>
        public int Position_Comparison_Target_Value { get; set; }
        /// <summary>
        /// 位置比较属性值
        /// </summary>
        public int Position_Comparison_Attribute_Value { get; set; }
    }
    /// <summary>
    /// 比较极性
    /// </summary>
    public enum PolarityComparison
    {
        /// <summary>
        /// 跳过
        /// </summary>
        Skip,
        /// <summary>
        /// 正向
        /// </summary>
        Positive_Direction,
        /// <summary>
        /// 反向
        /// </summary>
        Negative_Direction,
        /// <summary>
        /// 正反
        /// </summary>
        Positive_and_Negative
    }
    /// <summary>
    /// 触发输出
    /// </summary>
    public enum DO
    {
        DO1 = 1,
        DO2,
        DO3,
        DO4
    }

    public enum FryType
    {
        /// <summary>
        /// 未知
        /// </summary>
        None = 0,
        /// <summary>
        /// 开始飞拍
        /// </summary>
        Start,
        /// <summary>
        /// 结束飞拍
        /// </summary>
        End
    }
}
