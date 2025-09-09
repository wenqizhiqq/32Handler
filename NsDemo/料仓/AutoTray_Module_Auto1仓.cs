using HandlerData.TrayNozzleManager;
using NMotionCtrl;
using NProcUnit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NsDemo.料仓
{
    public class AutoTray_Module_Auto1仓 : BaseTrayModule
    {
        public enum TrayStatus
        {
            Empty_Tray,    //空盘
            No_Tray,       //无盘
            Full_Tray,     //满盘
            NO_Full_Tray,  //有盘但没满料
            UNKNOW         //未知
        }


        private static readonly Lazy<AutoTray_Module_Auto1仓> _instance =
        new Lazy<AutoTray_Module_Auto1仓>(() => new AutoTray_Module_Auto1仓());

        public static AutoTray_Module_Auto1仓 Instance => _instance.Value;

        public TrayStatus CurTrayStatus { get; set; } = TrayStatus.UNKNOW;

 
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测5_触发 = new IO_Input_Sensor("Auto1仓料盘检测5", 2);//设置触发2次高电平才有效
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测4_触发 = new IO_Input_Sensor("Auto1仓料盘检测4", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测3_触发 = new IO_Input_Sensor("Auto1仓料盘检测3", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘感应2_触发 = new IO_Input_Sensor("Auto1仓料盘感应2", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘感应1_触发 = new IO_Input_Sensor("Auto1仓料盘感应1", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测2_触发 = new IO_Input_Sensor("Auto1仓料盘检测2", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测1_触发 = new IO_Input_Sensor("Auto1仓料盘检测1", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘有无检测_触发 = new IO_Input_Sensor("Auto1仓料盘有无感应", 2);

        private static IO_Input_Sensor IO_Input_Sensor_满料感应 = new IO_Input_Sensor("Auto1仓满料感应", 2);


        private static IO_Input_Sensor IO_Input_Sensor_Auto1仓气缸1_负 = new IO_Input_Sensor("Auto1仓气缸1-", 2);
        private static IO_Input_Sensor IO_Input_Sensor_Auto1仓气缸2_负 = new IO_Input_Sensor("Auto1仓气缸2-", 2);
        private static IO_Input_Sensor IO_Input_Sensor_Auto1仓气缸3_负 = new IO_Input_Sensor("Auto1仓气缸3-", 2);
        private static IO_Input_Sensor IO_Input_Sensor_Auto1仓气缸4_负 = new IO_Input_Sensor("Auto1仓气缸4-", 2);

        private static IO_Input_Sensor IO_Input_Sensor_Auto1仓气缸1_正 = new IO_Input_Sensor("Auto1仓气缸1+", 2);
        private static IO_Input_Sensor IO_Input_Sensor_Auto1仓气缸2_正 = new IO_Input_Sensor("Auto1仓气缸2+", 2);
        private static IO_Input_Sensor IO_Input_Sensor_Auto1仓气缸3_正 = new IO_Input_Sensor("Auto1仓气缸3+", 2);
        private static IO_Input_Sensor IO_Input_Sensor_Auto1仓气缸4_正 = new IO_Input_Sensor("Auto1仓气缸4+", 2);

        /// <summary>
        /// Auto1仓Z轴是否在初始位
        /// </summary>
        /// <returns></returns>
        public bool isStation_在初始位()
        {
            NPoint point = new NPoint();
            point.index = -1;
            short id = m_motion.GetStationIDByName("Auto1-料盘仓");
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

        /// <summary>
        /// Auto1仓Z轴是否在初始位和分盘位之间
        /// </summary>
        /// <returns></returns>
        public bool isStation_在初始位和分盘位之间()
        {
            if (isStation_在初始位())
            {
                return false;
            }
            NPoint point = new NPoint();
            point.index = -1;
            short id = m_motion.GetStationIDByName("Auto1-料盘仓");
            m_motion.GetPoint(id, ref point);
            double CurPos = point.pos[0];


            NPoint Cur_initPos = new NPoint();
            Cur_initPos.name = "初始位";
            m_motion.GetPoint(id, ref Cur_initPos);
            double initPos = Cur_initPos.pos[0];



            NPoint Cur_DivicePos = new NPoint();
            Cur_DivicePos.name = "Z轴上盘到料仓-接料仓盘位";
            m_motion.GetPoint(id, ref Cur_DivicePos);
            double DivPos = Cur_DivicePos.pos[0];


            if (DivPos > CurPos && initPos < CurPos)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        private DateTime LastTip_FullBinAlarm = DateTime.MinValue;

        private bool isFirstInit = false;

        public void initModule()
        {
            if (isFirstInit)
            {
                return;
            }
            isFirstInit = true;
            //设置IO读取方法
            IO_Input_Sensor_料盘检测5_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘检测4_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘检测3_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘检测2_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘检测1_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘感应2_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘感应1_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘有无检测_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_Auto1仓气缸1_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_Auto1仓气缸2_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_Auto1仓气缸3_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_Auto1仓气缸4_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_Auto1仓气缸1_正.Func_ReadIO += ReadIO;
            IO_Input_Sensor_Auto1仓气缸2_正.Func_ReadIO += ReadIO;
            IO_Input_Sensor_Auto1仓气缸3_正.Func_ReadIO += ReadIO;
            IO_Input_Sensor_Auto1仓气缸4_正.Func_ReadIO += ReadIO;
            IO_Input_Sensor_满料感应.Func_ReadIO += ReadIO;
        }

   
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
            int sensor_检测5 = IO_Input_Sensor_料盘检测5_触发.ReadIO();
            int sensor_检测4 = IO_Input_Sensor_料盘检测4_触发.ReadIO();
            int sensor_检测3 = IO_Input_Sensor_料盘检测3_触发.ReadIO();
            int sensor_检测2 = IO_Input_Sensor_料盘检测2_触发.ReadIO();
            int sensor_检测1 = IO_Input_Sensor_料盘检测1_触发.ReadIO();
            int sensor_感应2 = IO_Input_Sensor_料盘感应2_触发.ReadIO();
            int sensor_感应1 = IO_Input_Sensor_料盘感应1_触发.ReadIO();
            int sensor_料盘有无 = IO_Input_Sensor_料盘有无检测_触发.ReadIO();
            int sensor_Auto1仓气缸1_正 = IO_Input_Sensor_Auto1仓气缸1_正.ReadIO();
            int sensor_Auto1仓气缸2_正 = IO_Input_Sensor_Auto1仓气缸2_正.ReadIO();
            int sensor_Auto1仓气缸3_正 = IO_Input_Sensor_Auto1仓气缸3_正.ReadIO();
            int sensor_Auto1仓气缸4_正 = IO_Input_Sensor_Auto1仓气缸4_正.ReadIO();                                                   
            int sensor_Auto1仓气缸1_负 = IO_Input_Sensor_Auto1仓气缸1_负.ReadIO();
            int sensor_Auto1仓气缸2_负 = IO_Input_Sensor_Auto1仓气缸2_负.ReadIO();
            int sensor_Auto1仓气缸3_负 = IO_Input_Sensor_Auto1仓气缸3_负.ReadIO();
            int sensor_Auto1仓气缸4_负 = IO_Input_Sensor_Auto1仓气缸4_负.ReadIO();
            int sensor_满仓感应       = IO_Input_Sensor_满料感应.ReadIO();



            if (sensor_检测5 == 0 || sensor_检测5 == (int)IO_Input_Sensor.Level.reading)
            {
                CurTrayStatus = TrayStatus.No_Tray;
            }
            else if (TrayManager.GetInstance().m_LoadTray.TrayIsFull())
            {
                CurTrayStatus = TrayStatus.Full_Tray;
            }
            else if (TrayManager.GetInstance().m_Auto1ULoadTray.GetMaterialsCount() > 0)
            {
                CurTrayStatus = TrayStatus.NO_Full_Tray;
            }
            else
            {
                CurTrayStatus = TrayStatus.Empty_Tray;
            }
            if (
                sensor_检测3 == 0 &&
                sensor_检测4 == 0 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&
                sensor_料盘有无 == 0
                )
            {//流道无料盘
                _procunit.PJumpStep(info.ProcID, (short)2, (short)0);
                return 0;
            }

            if (sensor_满仓感应 == 1)
            {//料盘仓满
                DateTime curTime = DateTime.Now;
                TimeSpan span = curTime - LastTip_FullBinAlarm;
                if (span.TotalMilliseconds > 5 * 60 * 1000)
                {
                    AddAlarmTip?.BeginInvoke("进料料仓料盘 已经为空,请及时上料", null, null);
                    LastTip_FullBinAlarm = DateTime.Now;
                }
            }


            if (
                sensor_检测3 == 1 &&
                sensor_检测4 == 1 &&
                sensor_检测5 == 1 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&
                TrayManager.GetInstance().m_Auto1ULoadTray.TrayIsFull()==true &&
                sensor_料盘有无 == 0
                )
            {  //检测5-检测4-检测3触发  满料
                _procunit.PJumpStep(info.ProcID, (short)2, (short)0);
                return 0;
            }
           else if (
                sensor_检测3 == 1 &&
                sensor_检测4 == 1 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&            
                sensor_料盘有无 == 0
                )
            {     //检测4-检测3触发
                _procunit.PJumpStep(info.ProcID, (short)2, (short)0);
                return 0;
            }
            else if (
                sensor_检测3 == 1 &&
                sensor_检测4 == 0 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&
                sensor_料盘有无 == 0
                )
            {      //检测3触发
                _procunit.PJumpStep(info.ProcID, (short)2, (short)0);
                return 0;
            }
            else if (
                  sensor_检测3 == 1 &&
                sensor_检测4 == 0 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 1 &&
                sensor_感应1 == 0 &&
                sensor_料盘有无 == 0
                )
            {    //检测3-感应2触发
                _procunit.PJumpStep(info.ProcID, (short)2, (short)0);
                return 0;
            }
            else if (
                sensor_检测3 == 0 &&
                sensor_检测4 == 0 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 1 &&
                sensor_感应1 == 0 &&
                sensor_料盘有无 == 1
                )
            {//感应2触发-料盘有无触发
                _procunit.PJumpStep(info.ProcID, (short)2, (short)0);
                return 0;
            }
            else if (
               sensor_检测3 == 0 &&
                sensor_检测4 == 0 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&
                sensor_料盘有无 == 1
                )
            {//料盘有无触发
                _procunit.PJumpStep(info.ProcID, (short)2, (short)0);
                return 0;
            }
            else if (
              sensor_检测3 == 0 &&
                sensor_检测4 == 0 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 1 &&
                sensor_料盘有无 == 1 &&
                isStation_在初始位() == true &&
                (
                  sensor_Auto1仓气缸1_正 == 1  ||
                  sensor_Auto1仓气缸2_正 == 1  ||
                  sensor_Auto1仓气缸3_正 == 1  ||
                  sensor_Auto1仓气缸4_正 == 1
                )
                )
            {//分盘气缸伸出-有无触发-感应1触发-在初始位
                _procunit.PJumpStep(info.ProcID, (short)2, (short)0);
                return 0;
            }
            else if (
              sensor_检测3 == 0 &&
                sensor_检测4 == 0 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 1 &&
                sensor_料盘有无 == 1 &&
                isStation_在初始位() == true &&
                (
                  sensor_Auto1仓气缸1_负 == 1 &&
                  sensor_Auto1仓气缸2_负 == 1 &&
                  sensor_Auto1仓气缸3_负 == 1 &&
                  sensor_Auto1仓气缸4_负 == 1
                )
                )
            {//分盘气缸缩回-有无触发-感应1触发-在初始位
                _procunit.PJumpStep(info.ProcID, (short)2, (short)0);
                return 0;
            }
            else if (
               sensor_检测3 == 0 &&
                sensor_检测4 == 0 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&
                sensor_料盘有无 == 1 &&
                isStation_在初始位() == false &&
                (
                  sensor_Auto1仓气缸1_正 == 1 ||
                  sensor_Auto1仓气缸2_正 == 1 ||
                  sensor_Auto1仓气缸3_正 == 1 ||
                  sensor_Auto1仓气缸4_正 == 1
                )
                )
            {//分盘气缸伸出-不在初始位-料盘有无触发
                _procunit.PJumpStep(info.ProcID, (short)2, (short)0);
                return 0;
            }
            else if (
              sensor_检测3 == 0 &&
                sensor_检测4 == 0 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&
                sensor_料盘有无 == 1 &&
                isStation_在初始位() == false &&
                (
                  sensor_Auto1仓气缸1_负 == 1 &&
                  sensor_Auto1仓气缸2_负 == 1 &&
                  sensor_Auto1仓气缸3_负 == 1 &&
                  sensor_Auto1仓气缸4_负 == 1
                )
                )
            {//分盘气缸缩回-不在初始位-料盘有无触发
                _procunit.PJumpStep(info.ProcID, (short)2, (short)0);
                return 0;
            }
            else if (
               sensor_检测3 == 0 &&
                sensor_检测4 == 0 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&
                sensor_料盘有无 == 0 
                )
            {//没有感应到料盘
                _procunit.PJumpStep(info.ProcID, (short)2, (short)0);
                return 0;
            }
            

           
            return 0;
        }

    }
}
