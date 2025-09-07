using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NsDemo.料仓
{
    public class IO_Input_Sensor
    {
        public string IOName { get; set; }

        /// <summary>
        /// 信号触发
        /// </summary>
        public int TriggerNum { get; set; }
        public IO_Input_Sensor(string strIOName,int TriggerNum)
        {
            IOName = strIOName;     
        }




        public Func<string, int> Func_ReadIO { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <returns>触发为1 没触发为0 读取失败为-1</returns>
        public int ReadIO()
        {
            return Func_ReadIO(IOName);
        }

    }
}
