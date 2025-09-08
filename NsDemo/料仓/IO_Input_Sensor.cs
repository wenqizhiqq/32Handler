using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NsDemo.料仓
{
    public class IO_Input_Sensor
    {
        public enum Level
        {
            reading = 2
        }
        /// <summary>
        /// 有效电平
        /// </summary>   
        public string IOName { get; set; }
        /// <summary>
        /// 信号触发
        /// </summary>
        public int TriggerNum { get; set; }

        /// <summary>
        /// 上次的信号结果
        /// </summary>
        public int LastRet { get; set; } = -1;

        /// <summary>
        /// 当前有效电平触发次数
        /// </summary>
        public int CurNum_Trigger { get; set; }

        public Func<string, int> Func_ReadIO { get; set; }

        public IO_Input_Sensor(string strIOName, int triggernum = 1)
        {
            IOName = strIOName;
            TriggerNum = triggernum;
        }

        /// <summary>
        ///读IO信号
        /// </summary>
        /// <returns>触发为1 没触发为0 读取失败为-1</returns>
        public int ReadIO()
        {
            int ret = Func_ReadIO(IOName);
            if (ret == LastRet) 
            { 
                CurNum_Trigger++; 
            }
            else
            {
                LastRet = ret;
                CurNum_Trigger = 0;
            }
            if(CurNum_Trigger >= TriggerNum)
            {
                return (int)Level.reading;
            }
            return ret;
        }

    }
}
