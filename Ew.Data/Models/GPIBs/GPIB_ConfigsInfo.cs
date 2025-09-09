using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZstdSharp.Unsafe;

namespace Ew.Data.Models.GPIBs
{
    public class GPIB_ConfigsInfo
    {
        public int TimeoutMilliseconds { get; set; }

        public string GPIB_Address { get; set; }

        /// <summary>
        /// 每个状态5秒超时
        /// </summary>
        public int StateTimeout { get; set; }

        /// <summary>
        /// 最大重试次数
        /// </summary>
        public int MaxRetries { get; set; }


        public bool CheckType { get; set; }

        public bool Check_GPIB { get; set; }

        public bool Check_TTL { get; set; }

        public bool Check_RS232 { get; set; }

        public bool Check_TCP { get; set; }

        public UInt16 AwaitTime { get; set; }

    }

    public class CleaerCounter
    {
        public bool H_报警计数 { get; set; }
        public bool H_测试统计 { get; set; }
        public bool H_上料计数 { get; set; }
        public bool H_接触次数 { get; set; }

        public bool H_下料计数 { get; set; }
        public bool H_时间数据 { get; set; }
    }
}
