using HandlerData.TrayNozzleManager;
using NMotionCtrl;
using NProcUnit;
using NVarConfig;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NsDemo.料仓
{
    public class INEmptyTray_Module_进空盘仓
    {
        private static readonly Lazy<INEmptyTray_Module_进空盘仓> _instance =
      new Lazy<INEmptyTray_Module_进空盘仓>(() => new INEmptyTray_Module_进空盘仓());

        public static INEmptyTray_Module_进空盘仓 Instance => _instance.Value;
        /// <summary>
        /// 流程
        /// </summary>
        private Unit _procunit = Unit.GetInstance();
        /// <summary>
        /// 变量
        /// </summary>
        private VarInteface m_reg = VarInteface.GetInstance();
        /// <summary>
        /// 工站
        /// </summary>
        private MotionCtrl m_motion = MotionCtrl.GetInstance();
        public enum TrayStatus
        {
            Tray,          //有盘
            No_Tray,       //无盘           
            UNKNOW         //未知
        }
        public TrayStatus CurTrayStatus { get; set; } = TrayStatus.UNKNOW;

        /// <summary>
        /// 是否复位
        /// </summary>
        private bool isAxisHome = false;

        //出空盘仓所有的  IO输入  
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测4_触发 = new IO_Input_Sensor("进空盘仓料盘检测4", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测3_触发 = new IO_Input_Sensor("进空盘仓料盘检测3", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测2_触发 = new IO_Input_Sensor("进空盘仓料盘检测2", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测1_触发 = new IO_Input_Sensor("进空盘仓料盘检测1", 2);

        private static IO_Input_Sensor IO_Input_Sensor_进空盘仓满料感应_触发 = new IO_Input_Sensor("进空盘仓满料感应", 2);

        private static IO_Input_Sensor IO_Input_Sensor_料盘感应2_触发 = new IO_Input_Sensor("进空盘料盘感应2", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘感应1_触发 = new IO_Input_Sensor("进空盘料盘感应1", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘有无检测_触发 = new IO_Input_Sensor("进空盘仓料盘有无感应", 2);
        private static IO_Input_Sensor IO_Input_Sensor_分盘气缸1_负 = new IO_Input_Sensor("进空盘仓气缸1-", 2);
        private static IO_Input_Sensor IO_Input_Sensor_分盘气缸2_负 = new IO_Input_Sensor("进空盘仓气缸2-", 2);
        private static IO_Input_Sensor IO_Input_Sensor_分盘气缸3_负 = new IO_Input_Sensor("进空盘仓气缸3-", 2);
        private static IO_Input_Sensor IO_Input_Sensor_分盘气缸4_负 = new IO_Input_Sensor("进空盘仓气缸4-", 2);
        private static IO_Input_Sensor IO_Input_Sensor_分盘气缸1_正 = new IO_Input_Sensor("进空盘仓气缸1+", 2);
        private static IO_Input_Sensor IO_Input_Sensor_分盘气缸2_正 = new IO_Input_Sensor("进空盘仓气缸2+", 2);
        private static IO_Input_Sensor IO_Input_Sensor_分盘气缸3_正 = new IO_Input_Sensor("进空盘仓气缸3+", 2);
        private static IO_Input_Sensor IO_Input_Sensor_分盘气缸4_正 = new IO_Input_Sensor("进空盘仓气缸4+", 2);

        /// <summary>
        /// 设置模组回原成功
        /// </summary>
        public void SetAxisHomeFinish()
        {
            isAxisHome = true;
        }

        /// <summary>
        /// 上次预空仓报警时间
        /// </summary>
        private DateTime LastTip_preEmptyBinAlarm = DateTime.MinValue;

        /// <summary>
        /// 上次空仓报警时间
        /// </summary>
        private DateTime LastTip_EmptyBinAlarm = DateTime.MinValue;

        /// <summary>
        ///  仓Z轴是否在初始位
        /// </summary>
        /// <returns></returns>
        public bool isStation_在初始位()
        {
            NPoint point = new NPoint();
            point.index = -1;
            short id = m_motion.GetStationIDByName("进空盘仓");
            m_motion.GetPoint(id, ref point);
            double CurPos = point.pos[0];


            NPoint Cur_initPos = new NPoint();
            Cur_initPos.name = "初始位";
            m_motion.GetPoint(id, ref Cur_initPos);
            double initPos = Cur_initPos.pos[0];

            double offset = CurPos - initPos;
            if (offset < 0)
            {//低于初始位都算初始位
                return true;
            }
            else if (Math.Abs(offset) < 0.3)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool isStation_在分盘气缸以上()
        {
            NPoint point = new NPoint();
            point.index = -1;
            short id = m_motion.GetStationIDByName("进空盘仓");
            m_motion.GetPoint(id, ref point);
            double CurPos = point.pos[0];


            NPoint Cur_initPos = new NPoint();
            Cur_initPos.name = "Z轴上盘到料仓-接料仓盘位";
            m_motion.GetPoint(id, ref Cur_initPos);
            double initPos = Cur_initPos.pos[0];

     
            if (CurPos > initPos)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public int ReadIO(string IOName)
        {
            return m_motion.ReadIO(IOName);
        }

        private bool isFirstInit = false;
        public void initModule()
        {
            if (isFirstInit)
            {
                return;
            }
            isFirstInit = true;
            //设置IO读取方法

            IO_Input_Sensor_料盘检测4_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘检测3_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘感应2_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘感应1_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘有无检测_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸1_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸2_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸3_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸4_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸1_正.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸2_正.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸3_正.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸4_正.Func_ReadIO += ReadIO;
        }

        public Action<string> AddAlarmTip { get; set; }

        /// <summary>
        /// 消息处理
        /// </summary>
        /// <returns></returns>
        public int Runfun(NotifyInfo info)
        {
            //初始化
            initModule();
            if (!isAxisHome)
            {//未复位
                _procunit.PJumpStep(info.ProcID, (short)1, (short)0);//空
                return 0;
            }

            int sensor_检测4 = IO_Input_Sensor_料盘检测4_触发.ReadIO();
            int sensor_检测3 = IO_Input_Sensor_料盘检测3_触发.ReadIO();
            int sensor_检测2 = IO_Input_Sensor_料盘检测2_触发.ReadIO();
            int sensor_检测1 = IO_Input_Sensor_料盘检测1_触发.ReadIO();

            int sensor_感应2 = IO_Input_Sensor_料盘感应2_触发.ReadIO();
            int sensor_感应1 = IO_Input_Sensor_料盘感应1_触发.ReadIO();

            int sensor_料盘有无 = IO_Input_Sensor_料盘有无检测_触发.ReadIO();

            int sensor_满料感应 = IO_Input_Sensor_进空盘仓满料感应_触发.ReadIO();

            int sensor_分盘气缸1_正 = IO_Input_Sensor_分盘气缸1_正.ReadIO();
            int sensor_分盘气缸2_正 = IO_Input_Sensor_分盘气缸2_正.ReadIO();
            int sensor_分盘气缸3_正 = IO_Input_Sensor_分盘气缸3_正.ReadIO();
            int sensor_分盘气缸4_正 = IO_Input_Sensor_分盘气缸4_正.ReadIO();

            int sensor_分盘气缸1_负 = IO_Input_Sensor_分盘气缸1_负.ReadIO();
            int sensor_分盘气缸2_负 = IO_Input_Sensor_分盘气缸2_负.ReadIO();
            int sensor_分盘气缸3_负 = IO_Input_Sensor_分盘气缸3_负.ReadIO();
            int sensor_分盘气缸4_负 = IO_Input_Sensor_分盘气缸4_负.ReadIO();

            if (sensor_检测1 == 0)
            {//空仓报警
                DateTime curTime = DateTime.Now;
                TimeSpan span = curTime - LastTip_EmptyBinAlarm;
                if (span.TotalMilliseconds > 5 * 60 * 1000)
                {
                    AddAlarmTip?.BeginInvoke("进空盘仓料盘 已经为空,请及时上料", null, null);
                    LastTip_EmptyBinAlarm = DateTime.Now;
                }
            }
            else if (sensor_检测2 == 0)
            {//预空仓报警
                DateTime curTime = DateTime.Now;
                TimeSpan span = curTime - LastTip_preEmptyBinAlarm;
                if (span.TotalMilliseconds > 5 * 60 * 1000)
                {
                    AddAlarmTip?.BeginInvoke("进空盘仓料盘 即将为空,请及时上料", null, null);
                    LastTip_preEmptyBinAlarm = DateTime.Now;
                }
            }




            if (sensor_检测4 == 0 || sensor_检测4 == (int)IO_Input_Sensor.Level.reading)
            {
                CurTrayStatus = TrayStatus.No_Tray;
            }
            else
            {
                CurTrayStatus = TrayStatus.Tray;
            }



            if (
                sensor_检测3 == 1 &&
                sensor_检测4 == 1 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&
                sensor_料盘有无 == 0 
                )
            {//检测3 4  触发   
                _procunit.PJumpStep(info.ProcID, (short)3, (short)0);
                return 0;
            }
            else if (
                sensor_检测3 == 1 &&
                sensor_检测4 == 0 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&
      
                sensor_料盘有无 == 0)
            {//检测3  触发
                _procunit.PJumpStep(info.ProcID, (short)4, (short)0);
                return 0;
            }
            else if (
                sensor_检测3 == 1 &&
                sensor_检测4 == 0 &&
                sensor_感应2 == 1 &&
                sensor_感应1 == 0 &&
             
                sensor_料盘有无 == 0)
            {//检测3  感应2触发
                _procunit.PJumpStep(info.ProcID, (short)5, (short)0);
                return 0;
            }
            else if (
                sensor_检测3 == 1 &&
                sensor_检测4 == 0 &&
                sensor_感应2 == 1 &&
                sensor_感应1 == 0 &&
           
                sensor_料盘有无 == 1)
            {//检测3  感应2  有无触发
                _procunit.PJumpStep(info.ProcID, (short)5, (short)0);
                return 0;
            }
            else if (
                sensor_检测3 == 0 &&
                sensor_检测4 == 0 &&
                sensor_感应2 == 1 &&
                sensor_感应1 == 0 &&
          
                sensor_料盘有无 == 1)
            {//感应2  有无触发
                _procunit.PJumpStep(info.ProcID, (short)6, (short)0);
                return 0;
            }
            else if (
                sensor_检测3 == 0 &&
                sensor_检测4 == 0 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&
       
                sensor_料盘有无 == 1)
            {//有无触发
                _procunit.PJumpStep(info.ProcID, (short)7, (short)0);
                return 0;
            }



            else if (
                 sensor_检测3 == 0 &&
                 sensor_检测4 == 0 &&
                 sensor_感应2 == 0 &&
                 sensor_感应1 == 1 &&
                 sensor_料盘有无 == 1 &&
     
                 (
                 sensor_分盘气缸1_正 == 1 ||
                 sensor_分盘气缸2_正 == 1 ||
                 sensor_分盘气缸3_正 == 1 ||
                 sensor_分盘气缸4_正 == 1
                 )
                 )
            {//料盘有无-感应1触发-分盘气缸伸出
                _procunit.PJumpStep(info.ProcID, (short)8, (short)0);
                return 0;
            }
            else if (
                 sensor_检测3 == 0 &&
                 sensor_检测4 == 0 &&
      
                 sensor_感应2 == 0 &&
                 sensor_感应1 == 0 &&
                 sensor_料盘有无 == 1 &&
                 (
                 sensor_分盘气缸1_正 == 1 ||
                 sensor_分盘气缸2_正 == 1 ||
                 sensor_分盘气缸3_正 == 1 ||
                 sensor_分盘气缸4_正 == 1 
                 )
                 )
            {//料盘有无-感应1触发-分盘气缸缩回
                _procunit.PJumpStep(info.ProcID, (short)9,(short)0);
                return 0;
            }
            else if (
                sensor_检测3 == 0 &&
                sensor_检测4 == 0 &&
   
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&
                sensor_料盘有无 == 1 &&
                isStation_在初始位() == false &&
                (
                 sensor_分盘气缸1_正 == 1 ||
                 sensor_分盘气缸2_正 == 1 ||
                 sensor_分盘气缸3_正 == 1 ||
                 sensor_分盘气缸4_正 == 1
                )
                )
            {//料盘有无-Z轴不在初始位-分盘气缸伸出
                _procunit.PJumpStep(info.ProcID, (short)10, (short)0);
                return 0;
            }
            else if (
                 sensor_检测3 == 0 &&
                 sensor_检测4 == 0 &&       
                 sensor_感应2 == 0 &&
                 sensor_感应1 == 0 &&
                 sensor_料盘有无 == 1 &&
                 isStation_在初始位() == false &&
                 (
                  sensor_分盘气缸1_负 == 1 &&
                  sensor_分盘气缸2_负 == 1 &&
                  sensor_分盘气缸3_负 == 1 &&
                  sensor_分盘气缸4_负 == 1
                 )
                 )
            {//料盘有无-Z轴不在初始位-分盘气缸缩回
                _procunit.PJumpStep(info.ProcID, (short)11, (short)0);
                return 0;
            }
              else  if (
              sensor_检测3 == 0 &&
              sensor_检测4 == 0 &&
              sensor_感应2 == 0 &&
              sensor_感应1 == 0 &&
              sensor_料盘有无 == 0
              )
            {//流道无料盘--
                _procunit.PJumpStep(info.ProcID, (short)2, (short)0);
                return 0;
            }
            else
                return 0;
        }
    }
}
