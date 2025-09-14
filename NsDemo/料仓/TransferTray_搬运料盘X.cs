using NInterface;
using NMotionCtrl;
using NProcUnit;
using NVarConfig;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NsDemo.料仓
{
    public class TransferTray_搬运料盘X
    {

        #region   对外参数
        #region  ===================UI参数======================
        /// <summary>
        /// 对应于金海通的参数
        /// </summary>
        // 1. 真空检查时间 / 抓盘确认时间 料盘搬运臂机构抓盘完成的确认时间
        public int VacuumCheckTime { get; set; } = 500;
        // 2. 真空释放时间 / 放盘确认时间 料盘搬运臂机构放盘完成的确认时间
        public int VacuumReleaseTime { get; set; }
        // 3. 空吸取超时 / 抓盘失败超时 抓盘失败超时检测的时间设定
        private int _EmptySuctionTimeout;
        public int EmptySuctionTimeout
        {
            get { return _EmptySuctionTimeout; }
            set { _EmptySuctionTimeout = value; m_reg.SetDValue("空吸取超时/抓盘失败超时", value); }
        }
        #endregion




        /// <summary>
        ///  料盘搬运臂机构   放盘完成的确认时间
        /// </summary>
        public void VacuumReleaseTime_Check()
        {
            bool isOK = IO_Input_Sensor.CheckSignalStableForDuration(
                new List<string> { "料盘搬运夹爪-" },
                new List<int> { 1 },
                (P) => { return m_motion.ReadIO(P); },
                VacuumCheckTime
                );
            if (!isOK)
            {
                AddAlarmTip?.Invoke("料盘搬运夹爪松开料盘失败");
            }
        }


        /// <summary>
        /// 料盘搬运臂机构    抓盘完成的确认时间
        /// </summary>
        public void VacuumCheckTime_Check()
        {
            bool isOK = IO_Input_Sensor.CheckSignalStableForDuration(
                new List<string> { "料盘搬运夹爪有无感应", "料盘搬运夹爪+" },
                new List<int> { 1, 1 },
                (P) => { return m_motion.ReadIO(P); },
                VacuumCheckTime
                );
            if (!isOK)
            {
                AddAlarmTip?.Invoke("料盘搬运夹爪夹紧料盘失败");
            }
        }


        private int WaitMsTime = 5000;
        /// <summary>
        /// 搬运X等待模组回复  是否取盘完成信息
        /// </summary>
        /// <param name="NextPos"></param>
        public bool WaitForPickUp_Response_FromTrayModule(string NextPos)
        {
            DateTime checkTime = DateTime.Now;
            switch (NextPos)
            {
                case "进料仓": {
                        while (true)
                        {
                            TimeSpan span = DateTime.Now - checkTime;
                            if ((span.TotalMilliseconds > WaitMsTime) || (LoadingTray_Module_进料仓.Instance.isAskForMoveTray == false))
                            {
                                break;
                            }
                            if(span.TotalMilliseconds > WaitMsTime)
                            {
                                return false;
                            }
                            else
                            {
                                return true;
                            }
                        }
                        break;
                    }
                case "出空盘仓": { 
                        break;
                    }
                case "进空盘仓": {
                        while (true)
                        {
                            TimeSpan span = DateTime.Now - checkTime;
                            if ((span.TotalMilliseconds > WaitMsTime) || (INEmptyTray_Module_进空盘仓.Instance.isWaitForMoveTray == false))
                            {
                                break;
                            }
                            if (span.TotalMilliseconds > WaitMsTime)
                            {
                                return false;
                            }
                            else
                            {
                                return true;
                            }
                        }
                        break; 
                    }
                case "Auto1仓": {
                        break;
                    }
                case "Auto2仓": {
                        break;
                    }
                case "Auto3仓": {
                        break;
                    }
                default: {  break; }
            }
            return true;
        }


        /// <summary>
        /// 搬运X等待模组回复  是否放盘完成信息
        /// </summary>
        /// <param name="NextPos"></param>
        public bool WaitForPickDown_Response_FromTrayModule(string NextPos)
        {
            DateTime checkTime = DateTime.Now;
            switch (NextPos)
            {
                case "进料仓":
                    {        
                        break;
                    }
                case "出空盘仓":
                    {
                        while (true)
                        {
                            TimeSpan span = DateTime.Now - checkTime;
                            if ((span.TotalMilliseconds > WaitMsTime) || (OutEmptyTray_Module_出空盘仓.Instance.isWaitForTray == false))
                            {
                                break;
                            }
                            if (span.TotalMilliseconds > WaitMsTime)
                            {
                                return false;
                            }
                            else
                            {
                                return true;
                            }
                        }
                        break;
                    }
                case "进空盘仓":
                    {       
                        break;
                    }
                case "Auto1仓":
                    {
                        while (true)
                        {
                            TimeSpan span = DateTime.Now - checkTime;
                            if ((span.TotalMilliseconds > WaitMsTime) || (AutoTray_Module_Auto1仓.Instance.isAskForNewTray == false))
                            {
                                break;
                            }
                            if (span.TotalMilliseconds > WaitMsTime)
                            {
                                return false;
                            }
                            else
                            {
                                return true;
                            }
                        }
                        break;
                    }
                case "Auto2仓":
                    {
                        while (true)
                        {
                            TimeSpan span = DateTime.Now - checkTime;
                            if ((span.TotalMilliseconds > WaitMsTime) || (AutoTray_Module_Auto2仓.Instance.isAskForNewTray == false))
                            {
                                break;
                            }
                            if (span.TotalMilliseconds > WaitMsTime)
                            {
                                return false;
                            }
                            else
                            {
                                return true;
                            }
                        }
                        break;
                    }
                case "Auto3仓":
                    {
                        while (true)
                        {
                            TimeSpan span = DateTime.Now - checkTime;
                            if ((span.TotalMilliseconds > WaitMsTime) || (AutoTray_Module_Auto3仓.Instance.isAskForNewTray == false))
                            {
                                break;
                            }
                            if (span.TotalMilliseconds > WaitMsTime)
                            {
                                return false;
                            }
                            else
                            {
                                return true;
                            }
                        }
                        break;
                    }
                default: { break; }
            }
            return true;
        }


        /// <summary>
        /// 设置料盘去向
        /// </summary>
        /// <param name="pos"></param>
        public void SetTray_NextPosition(string NextPos)
        {
            switch(NextPos) 
            {
                case "进料仓":   { CurTray_NextPos = Tray_NextPosition.LoadTray; break; }
                case "出空盘仓": { CurTray_NextPos = Tray_NextPosition.OutEmptyTray; break; }
                case "进空盘仓": { CurTray_NextPos = Tray_NextPosition.InEmptyTray; break; }
                case "Auto1仓":  { CurTray_NextPos = Tray_NextPosition.Auto1; break; }
                case "Auto2仓":  { CurTray_NextPos = Tray_NextPosition.Auto2; break; }
                case "Auto3仓":  { CurTray_NextPos = Tray_NextPosition.Auto3; break; }
                default:         { CurTray_NextPos = Tray_NextPosition.UnKnow; break; }
            }          
        }


        /// <summary>
        /// 上料XY模组是否在左工作区
        /// </summary>
        /// <returns></returns>
        public bool isStation_上料XY在上料区()
        {
            NPoint point = new NPoint();
            point.index = -1;
            short id = m_motion.GetStationIDByName("上料XY工站");
            m_motion.GetPoint(id, ref point);
            double CurPos = point.pos[1];

            NPoint Cur_RightPos = new NPoint();
            Cur_RightPos.name = "搬运X避让安全点";
            m_motion.GetPoint(id, ref Cur_RightPos);
            double pos1 = Cur_RightPos.pos[1];

            if (CurPos > pos1)
            {
                return false;
            }
            return true;

        }


        /// <summary>
        /// 下料XY模组是否在右工作区
        /// </summary>
        /// <returns></returns>
        public bool isStation_下料XY在下料区()
        {
            NPoint point = new NPoint();
            point.index = -1;
            short id = m_motion.GetStationIDByName("下料XY工站");
            m_motion.GetPoint(id, ref point);
            double CurPos = point.pos[1];

            NPoint Cur_RightPos = new NPoint();
            Cur_RightPos.name = "搬运X避让安全点";
            m_motion.GetPoint(id, ref Cur_RightPos);
            double pos1 = Cur_RightPos.pos[1];

            if (CurPos > pos1)
            {
                return false;
            }
            return true;

        }


        public void SetTray_NextPosition_AfterTakenINEmptyTray()
        {
            if (AutoTray_Module_Auto1仓.Instance.isAskForNewTray == true)
            {//如果Auto1要盘  到Auto1放盘
                SetTray_NextPosition("Auto1仓");
            }
            else if (AutoTray_Module_Auto2仓.Instance.isAskForNewTray == true)
            {//如果Auto2要盘  到Auto2放盘
                SetTray_NextPosition("Auto2仓");
            }
            else if (AutoTray_Module_Auto3仓.Instance.isAskForNewTray == true)
            {//如果Auto3要盘  到Auto3放盘
                SetTray_NextPosition("Auto3仓");
            }
            else
            {
                SetTray_NextPosition("出空盘仓");
            }
        }



        /// <summary>
        /// 设置模组回原成功
        /// </summary>
        public void SetAxisHomeFinish()
        {
            isAxisHome = true;
        }



        /// <summary>
        /// 搬运X在左工作区？
        /// </summary>
        public bool isStation_在左工作区()
        {
            NPoint point = new NPoint();
            point.index = -1;
            short id = m_motion.GetStationIDByName("搬运料盘X");
            m_motion.GetPoint(id, ref point);
            double CurPos = point.pos[0];

            NPoint Cur_LeftPos = new NPoint();
            Cur_LeftPos.name = "出空盘仓上方位";
            m_motion.GetPoint(id, ref Cur_LeftPos);
            double pos1 = Cur_LeftPos.pos[0];

            if (CurPos < pos1)
            {
                return true;
            }
            return false;
        }


        /// <summary>
        /// 搬运X在右工作区？
        /// </summary>
        /// <returns></returns>
        public bool isStation_在右工作区()
        {
            NPoint point = new NPoint();
            point.index = -1;
            short id = m_motion.GetStationIDByName("搬运料盘X");
            m_motion.GetPoint(id, ref point);
            double CurPos = point.pos[0];

            NPoint Cur_RightPos = new NPoint();
            Cur_RightPos.name = "进空盘仓上方位";
            m_motion.GetPoint(id, ref Cur_RightPos);
            double pos1 = Cur_RightPos.pos[0];

            if (CurPos > pos1)
            {
                return true;
            }
            return false;
        }



        /// <summary>
        /// 搬运X在中继工作区？
        /// </summary>
        /// <returns></returns>
        public bool isStation_在中继工作区()
        {
            if (isStation_在左工作区() == false && isStation_在右工作区() == false)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        public int Runfun(NotifyInfo info)
        {
            initModule();
            if (!isAxisHome)
            {//未复位
                _procunit.PJumpStep(info.ProcID, (short)1, (short)0);//复位流程
                return 0;
            }

            int SensorStatus_夹爪有无感应 = IO_Input_Sensor_夹爪有无感应.ReadIO();
            int SensorStatus_夹爪夹紧_正 = IO_Input_Sensor_夹爪夹紧_正.ReadIO();
            int SensorStatus_夹爪夹紧_负 = IO_Input_Sensor_夹爪夹紧_负.ReadIO();

            if (SensorStatus_夹爪夹紧_正 == 1)
            {//检测是否夹着料盘
                if (SensorStatus_夹爪有无感应 == 0)
                {//没感应到料盘
                    AddAlarmTip?.Invoke("搬运X夹爪夹紧正信号触发，但是'料盘有无检测感应'未触发，请检查");
                    return 0;
                }
                if (isStation_在左工作区() == true)
                {
                    if (isStation_上料XY在上料区() == true)
                    {//上料模组危险，搬运X不能过去
                        return 0;
                    }
                    else
                    {
                        if (CurTray_NextPos == Tray_NextPosition.UnKnow ||
                            CurTray_NextPos == Tray_NextPosition.OutEmptyTray ||
                            CurTray_NextPos == Tray_NextPosition.Auto1 ||
                            CurTray_NextPos == Tray_NextPosition.Auto2 ||
                            CurTray_NextPos == Tray_NextPosition.Auto3)
                        {//左工作区到中继区
                            _procunit.PJumpStep(info.ProcID, (short)3, (short)0);
                        }
                        else if (CurTray_NextPos == Tray_NextPosition.LoadTray)
                        {//是否是重测模式，重测模式则可能送盘到进料仓放盘 
                            //_procunit.PJumpStep(info.ProcID, (short)4, (short)0);
                        }
                    }
                }
                else if (isStation_在中继工作区() == true)
                {
                    if ((CurTray_NextPos == Tray_NextPosition.UnKnow ||
                        CurTray_NextPos == Tray_NextPosition.OutEmptyTray)
                        &&
                        OutEmptyTray_Module_出空盘仓.Instance.isWaitForTray == true
                        )
                    {//中继到出空盘仓放盘
                        _procunit.PJumpStep(info.ProcID, (short)6, (short)0);
                    }
                    else if (CurTray_NextPos == Tray_NextPosition.Auto1 ||
                              CurTray_NextPos == Tray_NextPosition.Auto2 ||
                              CurTray_NextPos == Tray_NextPosition.Auto3)
                    {//中继到Auto区域放盘
                        if (isStation_下料XY在下料区() == true)
                        {//下料模组危险，搬运X不能过去
                            return 0;
                        }
                        if (AutoTray_Module_Auto1仓.Instance.isAskForNewTray == true)
                        {//如果Auto1要盘  到Auto1放盘
                            _procunit.PJumpStep(info.ProcID, (short)7, (short)0);
                        }
                        else if (AutoTray_Module_Auto2仓.Instance.isAskForNewTray == true)
                        {//如果Auto2要盘  到Auto2放盘
                            _procunit.PJumpStep(info.ProcID, (short)8, (short)0);
                        }
                        else if (AutoTray_Module_Auto3仓.Instance.isAskForNewTray == true)
                        {//如果Auto3要盘  到Auto3放盘
                            _procunit.PJumpStep(info.ProcID, (short)9, (short)0);
                        }
                    }
                    else if (CurTray_NextPos == Tray_NextPosition.LoadTray)
                    {//重测模式才需要放盘到进料仓

                    }
                }
                else if (isStation_在右工作区() == true)
                {
                    if (isStation_下料XY在下料区() == true)
                    {//下料模组危险，搬运X不能过去
                        return 0;
                    }
                    if (CurTray_NextPos == Tray_NextPosition.Auto1 &&
                        AutoTray_Module_Auto1仓.Instance.isAskForNewTray == true)
                    {
                        _procunit.PJumpStep(info.ProcID, (short)13, (short)0);
                    }
                    else if (CurTray_NextPos == Tray_NextPosition.Auto2 &&
                        AutoTray_Module_Auto2仓.Instance.isAskForNewTray == true)
                    {
                        _procunit.PJumpStep(info.ProcID, (short)14, (short)0);
                    }
                    else if (CurTray_NextPos == Tray_NextPosition.Auto3 &&
                        AutoTray_Module_Auto3仓.Instance.isAskForNewTray == true)
                    {
                        _procunit.PJumpStep(info.ProcID, (short)15, (short)0);
                    }
                    else if (CurTray_NextPos == Tray_NextPosition.OutEmptyTray &&
                        OutEmptyTray_Module_出空盘仓.Instance.isWaitForTray == true)
                    {
                        _procunit.PJumpStep(info.ProcID, (short)12, (short)0);
                    }
                    else if (CurTray_NextPos == Tray_NextPosition.LoadTray)
                    {//复测模式才可能出现
                        //_procunit.PJumpStep(info.ProcID, (short)16, (short)0);
                    }
                }
            }







            else if (SensorStatus_夹爪夹紧_正 == 0)
            {//检测没有夹着料盘
                if (isStation_在左工作区() == true)
                {
                    if (isStation_上料XY在上料区() == true)
                    {
                        return 0;
                    }
                    if (
                        LoadingTray_Module_进料仓.Instance.isAskForMoveTray == true &&
                        OutEmptyTray_Module_出空盘仓.Instance.isWaitForTray == true
                        )
                    {//进料仓要搬空盘  出空盘仓在等空盘
                        _procunit.PJumpStep(info.ProcID, (short)19, (short)0);
                    }
                    else
                    {
                        _procunit.PJumpStep(info.ProcID, (short)20, (short)0);
                    }
                }
                else if (isStation_在中继工作区() == true)
                {
                    if (
                        LoadingTray_Module_进料仓.Instance.isAskForMoveTray == true &&
                        OutEmptyTray_Module_出空盘仓.Instance.isWaitForTray == true
                        )
                    {//进料仓要搬空盘
                        _procunit.PJumpStep(info.ProcID, (short)22, (short)0);
                    }
                    else if (INEmptyTray_Module_进空盘仓.Instance.isWaitForMoveTray == true)
                    {//进空盘仓有盘，判断是否有Auto仓要盘
                        if (AutoTray_Module_Auto1仓.Instance.isAskForNewTray == true ||
                            AutoTray_Module_Auto2仓.Instance.isAskForNewTray == true ||
                            AutoTray_Module_Auto3仓.Instance.isAskForNewTray == true
                            )
                        {
                            _procunit.PJumpStep(info.ProcID, (short)23, (short)0);
                        }
                    }
                    else if (false)
                    {//重测模式才需要搬Auto仓的盘，目前先不写

                    }

                }
                else if (isStation_在右工作区() == true)
                {
                    if (isStation_下料XY在下料区() == true)
                    {
                        return 0;
                    }
                    if (false)
                    {//重测模式才需要搬Auto仓的盘，目前先不写

                    }
                    else
                    {
                        //直接回初始位
                        _procunit.PJumpStep(info.ProcID, (short)25, (short)0);
                    }
                }
            }

            return 0;

        }



        #endregion



        #region 私有部分

 


        private static readonly Lazy<TransferTray_搬运料盘X> _instance =
        new Lazy<TransferTray_搬运料盘X>(() => new TransferTray_搬运料盘X());

        public static TransferTray_搬运料盘X Instance => _instance.Value;
        private IO_Input_Sensor IO_Input_Sensor_夹爪有无感应 = new IO_Input_Sensor("料盘搬运夹爪有无感应", 2);
        private IO_Input_Sensor IO_Input_Sensor_夹爪夹紧_正 = new IO_Input_Sensor("料盘搬运夹爪+", 2);
        private IO_Input_Sensor IO_Input_Sensor_夹爪夹紧_负 = new IO_Input_Sensor("料盘搬运夹爪-", 2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘搬运夹爪_正 = new IO_Input_Sensor("料盘搬运夹爪+", 1);
        private static IO_Input_Sensor IO_Input_Sensor_料盘搬运夹爪_负 = new IO_Input_Sensor("料盘搬运夹爪-", 1);


        public Action<string> AddAlarmTip { get; set; }
        public enum Tray_NextPosition
        {
            LoadTray,          //进料仓
            OutEmptyTray,      //出空盘仓
            InEmptyTray,       //进空盘仓
            Auto1,             //Auto1仓
            Auto2,             //Auto2仓
            Auto3,             //Auto3仓
            UnKnow             //未知
        }

        public Tray_NextPosition CurTray_NextPos { get; set; } = Tray_NextPosition.UnKnow;

        /// <summary>
        /// 流程
        /// </summary>
        public Unit _procunit = Unit.GetInstance();
        /// <summary>
        /// 变量
        /// </summary>
        public VarInteface m_reg = VarInteface.GetInstance();
        /// <summary>
        /// 工站
        /// </summary>
        public MotionCtrl m_motion = MotionCtrl.GetInstance();
        /// <summary>
        /// 是否复位
        /// </summary>
        private bool isAxisHome = false;



  

        private bool isFirstInit = false;
        private int ReadIO(string IOName)
        {
            return m_motion.ReadIO(IOName);
        }
        private void initModule()
        {
            if (isFirstInit)
            {
                return;
            }
            isFirstInit = true;
            //设置IO读取方法

            IO_Input_Sensor_夹爪有无感应.Func_ReadIO += ReadIO;
            IO_Input_Sensor_夹爪夹紧_正.Func_ReadIO += ReadIO;
            IO_Input_Sensor_夹爪夹紧_负.Func_ReadIO += ReadIO;
        }


        #endregion








    }
}
