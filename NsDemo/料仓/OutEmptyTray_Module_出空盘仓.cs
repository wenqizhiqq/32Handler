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
    public class OutEmptyTray_Module_出空盘仓: BaseTrayModule
    {

        #region  对外参数
        /// <summary>
        /// 通知当前搬运X 当前料盘为空
        /// </summary>
        private bool _isWaitForTray = false;
        public bool isWaitForTray
        {
            get { return _isWaitForTray; }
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

            int sensor_检测4 = IO_Input_Sensor_料盘检测4_触发.ReadIO();
            int sensor_检测3 = IO_Input_Sensor_料盘检测3_触发.ReadIO();
            int sensor_检测2 = IO_Input_Sensor_料盘检测2_触发.ReadIO();
            int sensor_检测1 = IO_Input_Sensor_料盘检测1_触发.ReadIO();



            int sensor_感应2 = IO_Input_Sensor_料盘感应2_触发.ReadIO();
            int sensor_感应1 = IO_Input_Sensor_料盘感应1_触发.ReadIO();

            int sensor_料盘有无 = IO_Input_Sensor_料盘有无检测_触发.ReadIO();

            int sensor_满料感应 = IO_Input_Sensor_出空盘仓满料感应_触发.ReadIO();

            int sensor_分盘气缸1_正 = IO_Input_Sensor_分盘气缸1_正.ReadIO();
            int sensor_分盘气缸2_正 = IO_Input_Sensor_分盘气缸2_正.ReadIO();
            int sensor_分盘气缸3_正 = IO_Input_Sensor_分盘气缸3_正.ReadIO();
            int sensor_分盘气缸4_正 = IO_Input_Sensor_分盘气缸4_正.ReadIO();

            int sensor_分盘气缸1_负 = IO_Input_Sensor_分盘气缸1_负.ReadIO();
            int sensor_分盘气缸2_负 = IO_Input_Sensor_分盘气缸2_负.ReadIO();
            int sensor_分盘气缸3_负 = IO_Input_Sensor_分盘气缸3_负.ReadIO();
            int sensor_分盘气缸4_负 = IO_Input_Sensor_分盘气缸4_负.ReadIO();

            if (sensor_满料感应 == 1)
            {//满料报警
                DateTime curTime = DateTime.Now;
                TimeSpan span = curTime - LastTip_FullBinAlarm;
                if (span.TotalMilliseconds > 5 * 60 * 1000)
                {
                    AddAlarmTip?.BeginInvoke("出空盘仓已满仓,请及时下盘", null, null);
                    LastTip_FullBinAlarm = DateTime.Now;
                }
            }

            if (sensor_检测4 == 0 && sensor_检测3 == 0)
            {
                _isWaitForTray = true;
            }
            else if(sensor_检测4 == 1 || sensor_检测3 == 1)
            {
                _isWaitForTray = false;
            }

            if (
                (sensor_检测3 == 1 && sensor_检测4 == 1) &&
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
                 sensor_感应2 == 1 &&
                 sensor_感应1 == 0 &&
                 sensor_料盘有无 == 0)
            {//感应2 
                _procunit.PJumpStep(info.ProcID, (short)6, (short)0);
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
                   isStation_在分盘位以上() == true &&
                   (
                   sensor_分盘气缸1_正 == 1 ||
                   sensor_分盘气缸2_正 == 1 ||
                   sensor_分盘气缸3_正 == 1 ||
                   sensor_分盘气缸4_正 == 1
                   )
                   )
            {//分盘伸出 有无 分盘位以上
                _procunit.PJumpStep(info.ProcID, (short)10, (short)0);
                return 0;
            }
            else if (
                  sensor_检测3 == 0 &&
                  sensor_检测4 == 0 &&
                  sensor_感应2 == 0 &&
                  sensor_感应1 == 0 &&
                  sensor_料盘有无 == 1 &&
                  isStation_在分盘位以下初始位以上() == true &&
                  (
                   sensor_分盘气缸1_正 == 1 ||
                   sensor_分盘气缸2_正 == 1 ||
                   sensor_分盘气缸3_正 == 1 ||
                   sensor_分盘气缸4_正 == 1
                 )
             )
            {//分盘伸出 有无 分盘位以下初始位以上
                _procunit.PJumpStep(info.ProcID, (short)10, (short)0);
                return 0;
            }
            else if (
                 sensor_检测3 == 0 &&
                 sensor_检测4 == 0 &&

                 sensor_感应2 == 0 &&
                 sensor_感应1 == 1 &&
                 sensor_料盘有无 == 1 &&

                 (
                 sensor_分盘气缸1_负 == 1 &&
                 sensor_分盘气缸2_负 == 1 &&
                 sensor_分盘气缸3_负 == 1 &&
                 sensor_分盘气缸4_负 == 1
                 )
                 )
            {//分盘缩回 感应1 有无
                _procunit.PJumpStep(info.ProcID, (short)9, (short)0);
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
            {//分盘缩回 感应1 有无
                _procunit.PJumpStep(info.ProcID, (short)11, (short)0);
                return 0;
            }
            else if (
                sensor_检测3 == 0 &&
                sensor_检测4 == 0 &&
                sensor_感应2 == 0 &&
                sensor_感应1 == 0 &&
                isStation_在分盘位以下初始位以上() == true&&
                sensor_料盘有无 == 1)
            {//有无触发
                _procunit.PJumpStep(info.ProcID, (short)7, (short)0);
                return 0;
            }
            else if (
              sensor_检测3 == 0 &&
              sensor_检测4 == 0 &&
              sensor_感应2 == 0 &&
              sensor_感应1 == 0 &&
              sensor_料盘有无  == 0)
            {//没有感应到料盘
                _procunit.PJumpStep(info.ProcID, (short)2, (short)0);
                return 0;
            }
            return 0;
        }
        #endregion


        #region    私有部分
        private readonly object _lockObj = new object();
        private static readonly Lazy<OutEmptyTray_Module_出空盘仓> _instance =
         new Lazy<OutEmptyTray_Module_出空盘仓>(() => new OutEmptyTray_Module_出空盘仓());
        private bool isSendTrayToMaterialBin = false;
        public static OutEmptyTray_Module_出空盘仓 Instance => _instance.Value;

        //出空盘仓所有的  IO输入  
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测4_触发 = new IO_Input_Sensor("出空盘仓料盘检测4", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测3_触发 = new IO_Input_Sensor("出空盘仓料盘检测3", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测2_触发 = new IO_Input_Sensor("出空盘仓料盘检测2", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测1_触发 = new IO_Input_Sensor("出空盘仓料盘检测1", 2);

        private static IO_Input_Sensor IO_Input_Sensor_出空盘仓满料感应_触发 = new IO_Input_Sensor("出空盘仓满料感应", 2);

        private static IO_Input_Sensor IO_Input_Sensor_料盘感应2_触发 = new IO_Input_Sensor("出空盘料盘感应2", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘感应1_触发 = new IO_Input_Sensor("出空盘料盘感应1", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘有无检测_触发 = new IO_Input_Sensor("出空盘仓料盘有无感应", 2);
        private static IO_Input_Sensor IO_Input_Sensor_分盘气缸1_负 = new IO_Input_Sensor("出空盘仓气缸1-", 2);
        private static IO_Input_Sensor IO_Input_Sensor_分盘气缸2_负 = new IO_Input_Sensor("出空盘仓气缸2-", 2);
        private static IO_Input_Sensor IO_Input_Sensor_分盘气缸3_负 = new IO_Input_Sensor("出空盘仓气缸3-", 2);
        private static IO_Input_Sensor IO_Input_Sensor_分盘气缸4_负 = new IO_Input_Sensor("出空盘仓气缸4-", 2);
        private static IO_Input_Sensor IO_Input_Sensor_分盘气缸1_正 = new IO_Input_Sensor("出空盘仓气缸1+", 2);
        private static IO_Input_Sensor IO_Input_Sensor_分盘气缸2_正 = new IO_Input_Sensor("出空盘仓气缸2+", 2);
        private static IO_Input_Sensor IO_Input_Sensor_分盘气缸3_正 = new IO_Input_Sensor("出空盘仓气缸3+", 2);
        private static IO_Input_Sensor IO_Input_Sensor_分盘气缸4_正 = new IO_Input_Sensor("出空盘仓气缸4+", 2);




        /// <summary>
        /// 上次满仓报警时间
        /// </summary>
        private DateTime LastTip_FullBinAlarm = DateTime.MinValue;
        /// <summary>
        ///  仓Z轴是否在初始位
        /// </summary>
        /// <returns></returns>
        private bool isStation_在初始位()
        {
            NPoint point = new NPoint();
            point.index = -1;
            short id = m_motion.GetStationIDByName("出空盘仓");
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
        private bool isStation_在分盘位以上()
        {
            NPoint point = new NPoint();
            point.index = -1;
            short id = m_motion.GetStationIDByName("出空盘仓");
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
        private bool isStation_在分盘位以下初始位以上()
        {
            NPoint point = new NPoint();
            point.index = -1;
            short id = m_motion.GetStationIDByName("出空盘仓");
            m_motion.GetPoint(id, ref point);
            double CurPos = point.pos[0];


            NPoint Cur_Pos1 = new NPoint();
            Cur_Pos1.name = "Z轴上盘到料仓-接料仓盘位";
            m_motion.GetPoint(id, ref Cur_Pos1);
            double Pos1 = Cur_Pos1.pos[0];


            NPoint Cur_Pos2 = new NPoint();
            Cur_Pos2.name = "初始位";
            m_motion.GetPoint(id, ref Cur_Pos2);
            double Pos2 = Cur_Pos2.pos[0];



            if (CurPos < Pos1 && CurPos > Pos2)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool isFirstInit = false;
        private void initModule()
        {    
            LineName = "出空盘仓流水线";
            if (isFirstInit)
            {
                return;
            }
            isFirstInit = true;
            //设置IO读取方法

            IO_Input_Sensor_料盘检测4_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘检测3_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘检测2_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘检测1_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘感应2_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘感应1_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘有无检测_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_出空盘仓满料感应_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸1_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸2_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸3_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸4_负.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸1_正.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸2_正.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸3_正.Func_ReadIO += ReadIO;
            IO_Input_Sensor_分盘气缸4_正.Func_ReadIO += ReadIO;
        }
        #endregion



    }
}
