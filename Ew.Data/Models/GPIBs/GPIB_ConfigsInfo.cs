using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
}
