using HandlerData.TrayNozzleManager;
using NMotionCtrl;
using NProcUnit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NsDemo.料仓
{
    public class AutoTray_Module_Auto3仓 : BaseTrayModule
    {

        #region===========对外参数============
        /// <summary>
        /// 敲击料盘
        /// </summary>
        public void KnockTheTray()
        {
            if (isKnockTray)
            {
                return;
            }
            int num = PlateTapCount;
            int msTime = PlateTapTime;
            while (num > 0)
            {
                m_motion.WriteIO("Auto3料仓敲击", 1);
                Thread.Sleep(msTime);
                m_motion.WriteIO("Auto3料仓敲击", 0);
                num--;
            }
            isKnockTray = true;
        }
        /// <summary>
        /// 设置强行下盘,通过这个参数实现强行让当前料盘下盘
        /// </summary>
        public void SetLiquidationFlag(bool isTrue)
        {
            lock (_lockObj)
            {
                isSendTrayToMaterialBin = isTrue;
            }          
        }
        /// <summary>
        /// 返回当前下盘标记状态
        /// </summary>
        /// <returns></returns>
        public bool GetLiquidationFlag()
        {
            lock (_lockObj)
            {
               return isSendTrayToMaterialBin ;
            }
        }
        /// <summary>
        /// 通知当前搬运X搬新盘
        /// </summary>
        private bool _isAskForNewTray  = false;
        public bool isAskForNewTray 
        { 
            get { return _isAskForNewTray; }
        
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
            int sensor_感应2_500 = IO_Input_Sensor_料盘感应2_触发.ReadIO(500);
            
            int sensor_感应1 = IO_Input_Sensor_料盘感应1_触发.ReadIO();
            int sensor_料盘有无 = IO_Input_Sensor_料盘有无检测_触发.ReadIO();
            int sensor_料盘有无_500 = IO_Input_Sensor_料盘有无检测_触发.ReadIO(500);
             
            int sensor_分盘气缸1_正 = IO_Input_Sensor_分盘气缸1_正.ReadIO();
            int sensor_分盘气缸2_正 = IO_Input_Sensor_分盘气缸2_正.ReadIO();
            int sensor_分盘气缸3_正 = IO_Input_Sensor_分盘气缸3_正.ReadIO();
            int sensor_分盘气缸4_正 = IO_Input_Sensor_分盘气缸4_正.ReadIO();
            int sensor_分盘气缸1_负 = IO_Input_Sensor_分盘气缸1_负.ReadIO();
            int sensor_分盘气缸2_负 = IO_Input_Sensor_分盘气缸2_负.ReadIO();
            int sensor_分盘气缸3_负 = IO_Input_Sensor_分盘气缸3_负.ReadIO();
            int sensor_分盘气缸4_负 = IO_Input_Sensor_分盘气缸4_负.ReadIO();
            int sensor_满仓感应 = IO_Input_Sensor_满料感应.ReadIO();
            int SensorStatus_搬运夹爪上下_正 = IO_Input_Sensor_搬运夹爪上下_正.ReadIO();
            int SensorStatus_搬运夹爪上下_负 = IO_Input_Sensor_搬运夹爪上下_负.ReadIO();
            if (sensor_检测5 == 0)
            {//下次满足sensor_检测5 == 1，需要敲盘
                isKnockTray = false;
            }

            if (sensor_检测3 == 0 &&
                sensor_检测4 == 0 &&
                sensor_检测5 == 0 )
            {
                isNewTrayNextCome = true;
            }
            if (
                sensor_检测3 == 1 &&
                sensor_检测4 == 1 &&
                sensor_检测5 == 1 &&
                SensorStatus_搬运夹爪上下_正 == 0 &&
                SensorStatus_搬运夹爪上下_负 == 1 &&
                isNewTrayNextCome)
            {
                isNewTrayNextCome = false;
                _isAskForNewTray = false;
                _procunit.PJumpStep(info.ProcID, (short)13, (short)0);
            }
            else if (sensor_满仓感应 == 1)
            {//料盘仓满
                DateTime curTime = DateTime.Now;
                TimeSpan span = curTime - LastTip_FullBinAlarm;
                if (span.TotalMilliseconds > 5 * 60 * 1000)
                {
                    AddAlarmTip?.BeginInvoke("Auto3料盘仓料盘 已经满仓,请及时清盘", null, null);
                    LastTip_FullBinAlarm = DateTime.Now;
                }
            }
            else if (
                   sensor_检测3 == 0 &&
                   sensor_检测4 == 0 &&
                   sensor_检测5 == 0 &&
                   sensor_感应2 == 0 &&
                   sensor_感应1 == 1 &&
                   isStation_在初始位() == true &&
                   sensor_料盘有无 == 1 &&
                   (
                     sensor_分盘气缸1_负 == 1 &&
                     sensor_分盘气缸2_负 == 1 &&
                     sensor_分盘气缸3_负 == 1 &&
                     sensor_分盘气缸4_负 == 1
                   )
                   )
            {  // 分盘缩回-有无-分盘气缸以下初始位以上      //////
                _procunit.PJumpStep(info.ProcID, (short)9, (short)0);
                return 0;
            }
            else if (
                sensor_检测3 == 0 &&
                sensor_检测4 == 0 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 0 &&
               // sensor_感应1 == 0 &&
                isStation_在初始位和分盘位之间() == true &&
                sensor_料盘有无 == 1 &&
                (
                  sensor_分盘气缸1_正 == 1 ||
                  sensor_分盘气缸2_正 == 1 ||
                  sensor_分盘气缸3_正 == 1 ||
                  sensor_分盘气缸4_正 == 1
            )
                )
            {  // 分盘伸出-有无-分盘气缸以下初始位以上      //////
                _procunit.PJumpStep(info.ProcID, (short)10, (short)0);
                return 0;
            }
            else if (
                sensor_检测3 == 0 &&
                sensor_检测4 == 0 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 0 &&
             //   sensor_感应1 == 0 &&
                isStation_在初始位和分盘位之间() == true &&
                sensor_料盘有无 == 1 &&
                (
                  sensor_分盘气缸1_负 == 1 &&
                  sensor_分盘气缸2_负 == 1 &&
                  sensor_分盘气缸3_负 == 1 &&
                  sensor_分盘气缸4_负 == 1
            )
                )
            {  //分盘缩回-有无-分盘气缸以下初始位以上   //////
                _procunit.PJumpStep(info.ProcID, (short)11, (short)0);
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
            {//流道无料盘///
                if(GetLiquidationFlag())
                {
                    SetLiquidationFlag(false);
                }      
                if(_isAskForNewTray == false) 
                { //通知搬运X搬运新盘
                    _isAskForNewTray = true; 
                }
                _procunit.PJumpStep(info.ProcID, (short)12, (short)0);
                return 0;
            }
            else if (
                isNewTrayNextCome == false &&
                sensor_检测3 == 1 &&
                sensor_检测4 == 1 &&
                sensor_检测5 == 1 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&
                (TrayManager.GetInstance().m_Auto3ULoadTray.TrayIsFull() == true || GetLiquidationFlag() == true)
                &&
                sensor_料盘有无 == 0
                )
            {  //检测5-检测4-检测3触发  满料  或者 强行下盘标记///
                _procunit.PJumpStep(info.ProcID, (short)2, (short)0);
                return 0;
            }
            else if
                 (
                    sensor_检测3 == 1 &&
                    sensor_检测4 == 1 &&
                    sensor_检测5 == 0 &&
                    sensor_感应2 == 0 &&
                    sensor_感应1 == 0 &&
                    sensor_料盘有无 == 0 &&
                    (TrayManager.GetInstance().m_Auto3ULoadTray.TrayIsFull() == true || GetLiquidationFlag() == true)
                 )
            {     //检测4-检测3触发 满料  或者 强行下盘标记///
                _procunit.PJumpStep(info.ProcID, (short)3, (short)0);
                return 0;
            }
            else if (
                sensor_检测3 == 1 &&
                sensor_检测4 == 0 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&
                sensor_料盘有无 == 0 &&
                (TrayManager.GetInstance().m_Auto3ULoadTray.TrayIsFull() == true || GetLiquidationFlag() == true)
                )
            {//检测3触发 满料  或者 强行下盘标记///
                _procunit.PJumpStep(info.ProcID, (short)4, (short)0);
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
            {    //检测3-感应2触发  ///
                _procunit.PJumpStep(info.ProcID, (short)5, (short)0);
                return 0;
            }
            else if (
                    sensor_检测3 == 0 &&
                    sensor_检测4 == 0 &&
                    sensor_检测5 == 0 &&
                    sensor_感应2 == 1 &&
                    sensor_感应1 == 0 &&
                    sensor_料盘有无 == 0
                    )
            {    //感应2触发  ///
                _procunit.PJumpStep(info.ProcID, (short)6, (short)0);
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
            {//感应2触发-料盘有无触发  ///
                _procunit.PJumpStep(info.ProcID, (short)6, (short)0);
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
                  sensor_分盘气缸1_正 == 1 ||
                  sensor_分盘气缸2_正 == 1 ||
                  sensor_分盘气缸3_正 == 1 ||
                  sensor_分盘气缸4_正 == 1
                )
             )
            {//分盘气缸伸出-有无触发-感应1触发-在初始位
                _procunit.PJumpStep(info.ProcID, (short)8, (short)0);
                return 0;
            }
            else if (
                    sensor_检测3 == 0 &&
                    sensor_检测4 == 0 &&
                    sensor_检测5 == 0 &&
                    sensor_感应2_500 == 0 &&
                    sensor_感应1 == 0 &&
                    sensor_料盘有无_500 == 1 &&
                    isStation_在初始位() == true

                    )
            {//料盘有无触发  ////
                _procunit.PJumpStep(info.ProcID, (short)7, (short)0);
                return 0;
            }
            return 0;
        }
        #endregion





        #region  私有部分
        /// <summary>
        /// Auto3仓Z轴是否在初始位
        /// </summary>
        /// <returns></returns>
        private bool isStation_在初始位()
        {
            NPoint point = new NPoint();
            point.index = -1;
            short id = m_motion.GetStationIDByName("Auto3-料盘仓");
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
        /// Auto3仓Z轴是否在初始位和分盘位之间
        /// </summary>
        /// <returns></returns>
        private bool isStation_在初始位和分盘位之间()
        {
            if (isStation_在初始位())
            {
                return false;
            }
            NPoint point = new NPoint();
            point.index = -1;
            short id = m_motion.GetStationIDByName("Auto3-料盘仓");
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
        /// <summary>
        /// 强行下盘标志
        /// </summary>
        private bool isSendTrayToMaterialBin = false;
        private readonly object _lockObj = new object();
        private static readonly Lazy<AutoTray_Module_Auto3仓> _instance =
        new Lazy<AutoTray_Module_Auto3仓>(() => new AutoTray_Module_Auto3仓());
        public static AutoTray_Module_Auto3仓 Instance => _instance.Value;
        private bool isKnockTray = false;
        private bool isNewTrayNextCome = false;//是否是新料盘
        private IO_Input_Sensor IO_Input_Sensor_料盘检测5_触发 = new IO_Input_Sensor("Auto3仓料盘检测5", 2);//设置触发2次高电平才有效
        private IO_Input_Sensor IO_Input_Sensor_料盘检测4_触发 = new IO_Input_Sensor("Auto3仓料盘检测4", 2);
        private IO_Input_Sensor IO_Input_Sensor_料盘检测3_触发 = new IO_Input_Sensor("Auto3仓料盘检测3", 2);
        private IO_Input_Sensor IO_Input_Sensor_料盘感应2_触发 = new IO_Input_Sensor("Auto3仓料盘感应2", 2);
        private IO_Input_Sensor IO_Input_Sensor_料盘感应1_触发 = new IO_Input_Sensor("Auto3仓料盘感应1", 2);
        private IO_Input_Sensor IO_Input_Sensor_料盘检测2_触发 = new IO_Input_Sensor("Auto3仓料盘检测2", 2);
        private IO_Input_Sensor IO_Input_Sensor_料盘检测1_触发 = new IO_Input_Sensor("Auto3仓料盘检测1", 2);
        private IO_Input_Sensor IO_Input_Sensor_料盘有无检测_触发 = new IO_Input_Sensor("Auto3仓料盘有无感应", 2);
        private IO_Input_Sensor IO_Input_Sensor_满料感应 = new IO_Input_Sensor("Auto3仓满料感应", 2);
        private IO_Input_Sensor IO_Input_Sensor_分盘气缸1_负 = new IO_Input_Sensor("Auto3仓气缸1-", 2);
        private IO_Input_Sensor IO_Input_Sensor_分盘气缸2_负 = new IO_Input_Sensor("Auto3仓气缸2-", 2);
        private IO_Input_Sensor IO_Input_Sensor_分盘气缸3_负 = new IO_Input_Sensor("Auto3仓气缸3-", 2);
        private IO_Input_Sensor IO_Input_Sensor_分盘气缸4_负 = new IO_Input_Sensor("Auto3仓气缸4-", 2);
        private IO_Input_Sensor IO_Input_Sensor_分盘气缸1_正 = new IO_Input_Sensor("Auto3仓气缸1+", 2);
        private IO_Input_Sensor IO_Input_Sensor_分盘气缸2_正 = new IO_Input_Sensor("Auto3仓气缸2+", 2);
        private IO_Input_Sensor IO_Input_Sensor_分盘气缸3_正 = new IO_Input_Sensor("Auto3仓气缸3+", 2);
        private IO_Input_Sensor IO_Input_Sensor_分盘气缸4_正 = new IO_Input_Sensor("Auto3仓气缸4+", 2);

        private IO_Input_Sensor IO_Input_Sensor_搬运夹爪上下_负 = new IO_Input_Sensor("料盘搬运上下-", 500);
        private IO_Input_Sensor IO_Input_Sensor_搬运夹爪上下_正 = new IO_Input_Sensor("料盘搬运上下+", 500);

        private DateTime LastTip_FullBinAlarm = DateTime.MinValue;
        private bool isFirstInit = false;

        private void initModule()
        {
            LineName = "Auto3仓流水线";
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
            IO_Input_Sensor_分盘气缸1_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸2_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸3_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸4_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸1_正.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸2_正.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸3_正.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸4_正.Func_ReadIO += ReadIO;
            IO_Input_Sensor_满料感应.Func_ReadIO += ReadIO;

            IO_Input_Sensor_搬运夹爪上下_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_搬运夹爪上下_正.Func_ReadIO += ReadIO;
        }

        #endregion

    }
}
