using HandlerData.TrayNozzleManager;
using NInterface;
using NMotionCtrl;
using NPOI.Util;
using NProcUnit;
using NVarConfig;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NsDemo.料仓
{
    //单例类
    public class LoadingTray_Module_进料仓: BaseTrayModule
    {//应用类  状态信息   IO名称
     //


        #region===========对外参数============
        /// <summary>
        /// 通知搬运X过来搬盘
        /// </summary>
        private bool _isAskForMoveTray = false;
        private readonly object _lockObj = new object();
        public bool isAskForMoveTray
        {
            get { return _isAskForMoveTray; }
        }
        /// <summary>
        /// 设置强行下盘,通过这个参数实现强行让当前料盘下盘  进料仓在退料模式时使用
        /// </summary>
        public void SetLiquidationFlag(bool isTrue)
        {
            lock (_lockObj)
            {
                isSendTrayToMaterialBin = isTrue;
            }
        }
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
            int msTime =  PlateTapTime;
            while (num > 0)
            {
                m_motion.WriteIO("进料仓敲击", 1);
                Thread.Sleep(msTime);
                m_motion.WriteIO("进料仓敲击", 0);
                num--;
            }
            isKnockTray = true;
        }

        /// <summary>
        /// 返回当前下盘标记状态
        /// </summary>
        /// <returns></returns>
        public bool GetLiquidationFlag()
        {
            lock (_lockObj)
            {
                return isSendTrayToMaterialBin;
            }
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
            int iocheckTime = 50;
            int sensor_检测5 = IO_Input_Sensor_料盘检测5_触发.ReadIO(iocheckTime);
            int sensor_检测4 = IO_Input_Sensor_料盘检测4_触发.ReadIO(iocheckTime);
            int sensor_检测3 = IO_Input_Sensor_料盘检测3_触发.ReadIO(iocheckTime);
 

            int sensor_检测2 = IO_Input_Sensor_料盘检测2_触发.ReadIO(iocheckTime);
            int sensor_检测1 = IO_Input_Sensor_料盘检测1_触发.ReadIO(iocheckTime);

            int sensor_感应2 = IO_Input_Sensor_料盘感应2_触发.ReadIO(iocheckTime);
            int sensor_感应1 = IO_Input_Sensor_料盘感应1_触发.ReadIO(iocheckTime);

            int sensor_料盘有无 = IO_Input_Sensor_料盘有无检测_触发.ReadIO(iocheckTime);

            int sensor_进料仓气缸1_正 = IO_Input_Sensor_进料仓气缸1_正.ReadIO(iocheckTime);
            int sensor_进料仓气缸2_正 = IO_Input_Sensor_进料仓气缸2_正.ReadIO(iocheckTime);
            int sensor_进料仓气缸3_正 = IO_Input_Sensor_进料仓气缸3_正.ReadIO(iocheckTime);
            int sensor_进料仓气缸4_正 = IO_Input_Sensor_进料仓气缸4_正.ReadIO(iocheckTime);

            int sensor_进料仓气缸1_负 = IO_Input_Sensor_进料仓气缸1_负.ReadIO(iocheckTime);
            int sensor_进料仓气缸2_负 = IO_Input_Sensor_进料仓气缸2_负.ReadIO(iocheckTime);
            int sensor_进料仓气缸3_负 = IO_Input_Sensor_进料仓气缸3_负.ReadIO(iocheckTime);
            int sensor_进料仓气缸4_负 = IO_Input_Sensor_进料仓气缸4_负.ReadIO(iocheckTime);

            if (sensor_检测1 == 0)
            {//空仓报警
                DateTime curTime = DateTime.Now;
                TimeSpan span = curTime - LastTip_EmptyBinAlarm;
                if (span.TotalMilliseconds > 5 * 60 * 1000)
                {
                    AddAlarmTip?.BeginInvoke("进料料仓料盘 已经为空,请及时上料", null, null);
                    LastTip_EmptyBinAlarm = DateTime.Now;
                }
            }
            else if (sensor_检测2 == 0)
            {//预空仓报警
                DateTime curTime = DateTime.Now;
                TimeSpan span = curTime - LastTip_preEmptyBinAlarm;
                if (span.TotalMilliseconds > 5 * 60 * 1000)
                {
                    AddAlarmTip?.BeginInvoke("进料料仓料盘 即将为空,请及时上料", null, null);
                    LastTip_preEmptyBinAlarm = DateTime.Now;
                }
            }
            if (sensor_检测5 == 0)
            {//下次满足sensor_检测5 == 1，需要敲盘
                isKnockTray = false;
            }

              if (
                sensor_检测3 == 1 &&
                sensor_检测4 == 1 &&
                sensor_检测5 == 1 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&
                sensor_料盘有无 == 0 &&
                TrayManager.GetInstance().m_LoadTray.GetMaterialsCount() > 0
                )
            {//检测3 4 5 触发   有料

                _procunit.PJumpStep(info.ProcID, (short)3, (short)0);
              
                return 0;
            }
            else if (
                sensor_检测3 == 1 &&
                sensor_检测4 == 1 &&
                sensor_检测5 == 1 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&
                sensor_料盘有无 == 0 &&
                TrayManager.GetInstance().m_LoadTray.GetMaterialsCount() == 0)
            {//检测3 4 5 触发   无料
                _isAskForMoveTray = true;
                _procunit.PJumpStep(info.ProcID, (short)4, (short)0);
                return 0;
            }
            else if (
                sensor_检测3 == 1 &&
                sensor_检测4 == 1 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&
                sensor_料盘有无 == 0)
            {//检测3 4  触发
                _procunit.PJumpStep(info.ProcID, (short)5, (short)0);
                return 0;
            }
            else if (
                sensor_检测3 == 1 &&
                sensor_检测4 == 0 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&
                sensor_料盘有无 == 0)
            {//检测3  触发
                _procunit.PJumpStep(info.ProcID, (short)6, (short)0);
                return 0;
            }
            else if (
                sensor_检测3 == 1 &&
                sensor_检测4 == 0 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 1 &&
                sensor_感应1 == 0 &&
                sensor_料盘有无 == 0)
            {//检测3  感应2触发
                _procunit.PJumpStep(info.ProcID, (short)7, (short)0);
                return 0;
            }
            else if (
                sensor_检测3 == 1 &&
                sensor_检测4 == 0 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 1 &&
                sensor_感应1 == 0 &&
                sensor_料盘有无 == 1)
            {//检测3  感应2  有无触发
                _procunit.PJumpStep(info.ProcID, (short)8, (short)0);
                return 0;
            }
            else if (
                sensor_检测3 == 0 &&
                sensor_检测4 == 0 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 1 &&
                sensor_感应1 == 0 &&
                sensor_料盘有无 == 1)
            {//感应2  有无触发
                _procunit.PJumpStep(info.ProcID, (short)9, (short)0);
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
                    sensor_进料仓气缸1_正 == 1 ||
                    sensor_进料仓气缸2_正 == 1 ||
                    sensor_进料仓气缸3_正 == 1 ||
                    sensor_进料仓气缸4_正 == 1
                   )
                   )
            {//料盘有无-Z轴不在初始位-分盘气缸伸出
                _procunit.PJumpStep(info.ProcID, (short)13, (short)0);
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
                   sensor_进料仓气缸1_负 == 1 &&
                   sensor_进料仓气缸2_负 == 1 &&
                   sensor_进料仓气缸3_负 == 1 &&
                   sensor_进料仓气缸4_负 == 1
                  )
                  )
            {//料盘有无-Z轴不在初始位-分盘气缸缩回
                _procunit.PJumpStep(info.ProcID, (short)14, (short)0);
                return 0;
            }
            else if (
                sensor_检测3 == 0 &&
                sensor_检测4 == 0 &&
                sensor_检测5 == 0 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&
                sensor_料盘有无 == 1)
            {//有无触发
                _procunit.PJumpStep(info.ProcID, (short)10, (short)0);
                return 0;
            }
            else if (
                 sensor_检测3 == 0 &&
                 sensor_检测4 == 0 &&
                 sensor_检测5 == 0 &&
                 sensor_感应2 == 0 &&
                 sensor_感应1 == 1 &&
                 sensor_料盘有无 == 1 &&
                 (
                 sensor_进料仓气缸1_正 == 1 ||
                 sensor_进料仓气缸2_正 == 1 ||
                 sensor_进料仓气缸3_正 == 1 ||
                 sensor_进料仓气缸4_正 == 1
                 )
                 )
            {//料盘有无-感应1触发-分盘气缸伸出
                _procunit.PJumpStep(info.ProcID, (short)11, (short)0);
                return 0;
            }
            else if (
                 sensor_检测3 == 0 &&
                 sensor_检测4 == 0 &&
                 sensor_检测5 == 0 &&
                 sensor_感应2 == 0 &&
                 sensor_感应1 == 1 &&
                 sensor_料盘有无 == 1 &&
                 (
                 sensor_进料仓气缸1_负 == 1 &&
                 sensor_进料仓气缸2_负 == 1 &&
                 sensor_进料仓气缸3_负 == 1 &&
                 sensor_进料仓气缸4_负 == 1
                 )
                 )
            {//料盘有无-感应1-触发-分盘气缸缩回
                _procunit.PJumpStep(info.ProcID, (short)12, (short)0);
                return 0;
            }


            else if (
                  sensor_检测3 == 0 &&
                  sensor_检测4 == 0 &&
                  sensor_检测5 == 0 &&
                  sensor_感应2 == 0 &&
                  sensor_感应1 == 0 &&
                  sensor_料盘有无 == 0 &&
                  sensor_检测1 == 1    &&
                  isStation_在初始位() == true &&
                  (
                   sensor_进料仓气缸1_正 == 1 ||
                   sensor_进料仓气缸2_正 == 1 ||
                   sensor_进料仓气缸3_正 == 1 ||
                   sensor_进料仓气缸4_正 == 1
                  )
                  )
            {//Z轴在初始位-分盘气缸伸出
                _procunit.PJumpStep(info.ProcID, (short)15, (short)0);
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
            {//流道无料盘
                if (GetLiquidationFlag() == true)
                {
                    SetLiquidationFlag(false);
                }
                if (_isAskForMoveTray == true)
                {
                    _isAskForMoveTray = false;
                }
                _procunit.PJumpStep(info.ProcID, (short)2, (short)0);
                return 0;
            }
            return 0;
        }

        #endregion









        #region  私有部分
        private static readonly Lazy<LoadingTray_Module_进料仓> _instance =
 new Lazy<LoadingTray_Module_进料仓>(() => new LoadingTray_Module_进料仓());

        public static LoadingTray_Module_进料仓 Instance => _instance.Value;



        private bool isSendTrayToMaterialBin = false;
        private bool isKnockTray = false;
        /// <summary>
        /// 进料仓Z轴是否在初始位
        /// </summary>
        /// <returns></returns>
        private bool isStation_在初始位()
        {
            NPoint point = new NPoint();
            point.index = -1;
            short id = m_motion.GetStationIDByName("进料盘仓");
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
        /// 进料仓Z轴是否在初始位和分盘位之间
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
            short id = m_motion.GetStationIDByName("进料盘仓");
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
        /// 上次预空仓报警时间
        /// </summary>
        private DateTime LastTip_preEmptyBinAlarm = DateTime.MinValue;

        /// <summary>
        /// 上次空仓报警时间
        /// </summary>
        private DateTime LastTip_EmptyBinAlarm = DateTime.MinValue;


        //进料仓所有的  IO输入  
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测5_触发 = new IO_Input_Sensor("进料仓料盘检测5", 2);//设置触发2次高电平才有效
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测4_触发 = new IO_Input_Sensor("进料仓料盘检测4", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测3_触发 = new IO_Input_Sensor("进料仓料盘检测3", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘感应2_触发 = new IO_Input_Sensor("进料仓料盘感应2", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘感应1_触发 = new IO_Input_Sensor("进料仓料盘感应1", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测2_触发 = new IO_Input_Sensor("进料仓料盘检测2", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测1_触发 = new IO_Input_Sensor("进料仓料盘检测1", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘有无检测_触发 = new IO_Input_Sensor("进料仓料盘有无感应", 2);

        private static IO_Input_Sensor IO_Input_Sensor_进料仓气缸1_负 = new IO_Input_Sensor("进料仓气缸1-", 2);
        private static IO_Input_Sensor IO_Input_Sensor_进料仓气缸2_负 = new IO_Input_Sensor("进料仓气缸2-", 2);
        private static IO_Input_Sensor IO_Input_Sensor_进料仓气缸3_负 = new IO_Input_Sensor("进料仓气缸3-", 2);
        private static IO_Input_Sensor IO_Input_Sensor_进料仓气缸4_负 = new IO_Input_Sensor("进料仓气缸4-", 2);

        private static IO_Input_Sensor IO_Input_Sensor_进料仓气缸1_正 = new IO_Input_Sensor("进料仓气缸1+", 2);
        private static IO_Input_Sensor IO_Input_Sensor_进料仓气缸2_正 = new IO_Input_Sensor("进料仓气缸2+", 2);
        private static IO_Input_Sensor IO_Input_Sensor_进料仓气缸3_正 = new IO_Input_Sensor("进料仓气缸3+", 2);
        private static IO_Input_Sensor IO_Input_Sensor_进料仓气缸4_正 = new IO_Input_Sensor("进料仓气缸4+", 2);





        private bool isFirstInit = false;

        private void initModule()
        {
 
            LineName = "进料仓流水线";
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
            IO_Input_Sensor_进料仓气缸1_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_进料仓气缸2_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_进料仓气缸3_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_进料仓气缸4_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_进料仓气缸1_正.Func_ReadIO += ReadIO;
            IO_Input_Sensor_进料仓气缸2_正.Func_ReadIO += ReadIO;
            IO_Input_Sensor_进料仓气缸3_正.Func_ReadIO += ReadIO;
            IO_Input_Sensor_进料仓气缸4_正.Func_ReadIO += ReadIO;
        }

        #endregion











    }
}
