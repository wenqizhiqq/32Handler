using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ew.Data.Enums
{
    public enum StatisticsMode
    {

        All = 0,
        InArm = 1,
        Index = 2,
        OutArm = 3,
        Shuttle = 4,
        TrayArm = 5,
        None,
        /// <summary>
        /// 按批次统计
        /// </summary>
        ByBatch,
        /// <summary>
        /// 累计统计
        /// </summary>
        Cumulative,
        /// <summary>
        /// 开机后统计
        /// </summary>
        SinceStartup,
        /// <summary>
        /// 模组统计
        /// </summary>
        ModModlule,
    }
}
