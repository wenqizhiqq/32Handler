using System;
using System.Collections.Generic;
using System.Diagnostics;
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
        /// 当前有效电平触发时长
        /// </summary>
        public DateTime Last_Trigger { get; set; }

        public Func<string, int> Func_ReadIO { get; set; }

        public IO_Input_Sensor(string strIOName, int triggernum = 1)
        {
            IOName = strIOName;
            TriggerNum = triggernum;
        }
        /// <summary>
        /// 判断IO信号是否保持了多久的信号
        /// </summary>
        /// <param name="IO_name"></param>
        /// <param name="targetState"></param>
        /// <param name="func"></param>
        /// <param name="durationMilliseconds"></param>
        /// <returns></returns>
        public static bool CheckSignalStableForDuration(List<string>IO_name,
        List<int> targetState,Func<string,int> func,
        int durationMilliseconds)
        {
            var stopwatch = Stopwatch.StartNew();
            while (stopwatch.ElapsedMilliseconds < durationMilliseconds)
            {
                for(int index=0; index< IO_name.Count; index++)
                {
                    if (func(IO_name[index]) != targetState[index])
                    {
                        return false;
                    }
                }              
                System.Threading.Thread.Sleep(50);  // 每 50ms 检查一次（可调整）
            }
            return true;
        }


        /// <summary>
        /// 判断IO信号是否保持了多久的信号
        /// </summary>
        /// <param name="isTrue"></param>
        /// <param name="msTime"></param>
        /// <returns></returns>
        public bool ReadIO_Duration(bool targetState, int checkDurationMilliseconds)
        {
            bool isSignalStable = CheckSignalStableForDuration(
                new List<string> { IOName },
                new List<int>() { 1 },
                Func_ReadIO, checkDurationMilliseconds);         
            return isSignalStable;
        }

     
        /// <summary>
        ///读IO信号  信号保持一定时间才有效
        /// </summary>
        /// <returns>触发为1 没触发为0 读取中为2</returns>
        public int ReadIO(int msTime = 50)
        {
            int ret = Func_ReadIO(IOName);

            if (ret != LastRet)
            {
                LastRet = ret;
                Last_Trigger = DateTime.Now;
            }
            TimeSpan span = DateTime.Now - Last_Trigger;
            if (span.TotalMilliseconds >= msTime)
            {
                return LastRet;
            }
            return 2;
        }

    }
}
