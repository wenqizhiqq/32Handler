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
            highLevel = 1,
            lowLevel = 0
        }
        /// <summary>
        /// 有效电平
        /// </summary>
        public Level Level_Active { get; set; }
        /// <summary>
        /// 无效电平
        /// </summary>
        public Level Level_InActive { get; set; }
        


        public string IOName { get; set; }
        /// <summary>
        /// 信号触发
        /// </summary>
        public int TriggerNum_Active { get; set; }



        /// <summary>
        /// 当前有效电平触发次数
        /// </summary>
        public int CurNum_ActiveTrigger { get; set; }



        public Func<string, int> Func_ReadIO { get; set; }


        public IO_Input_Sensor(string strIOName, int triggernum = 1, Level level_有信号 = Level.highLevel)
        {
            IOName = strIOName;
            TriggerNum_Active = triggernum;
            Level_Active = level_有信号;
            if(level_有信号 == Level.highLevel)
            {
                Level_InActive = Level.lowLevel;
            }
            else
            {
                Level_InActive = Level.highLevel;
            }
        }



        /// <summary>
        ///读IO信号
        /// </summary>
        /// <returns>触发为1 没触发为0 读取失败为-1</returns>
        public int ReadIO()
        {
            int ret = Func_ReadIO(IOName);

            if(Level_Active == Level.highLevel)
            {
                if(ret == 1)
                {
                    CurNum_ActiveTrigger++;
                }
            }

            else if (Level_Active == Level.lowLevel)
            {
                if (ret == 0)
                {
                    CurNum_ActiveTrigger++;
                }
            }


            if(CurNum_ActiveTrigger >= TriggerNum_Active)
            {
                return (int)Level_Active;
            }
            else
            {
                return (int)Level_InActive;
            }
            


        }

    }
}
