using HandlerData.Nozzles;
using NVarConfig;
using HandlerData.Trays;
using HandlerData.UIData;
using System.Collections.Generic;
using HandlerData.FileOperation;
using System.Data.SqlClient;
using System.Windows.Forms;
using HandlerLog;

namespace HandlerData.TrayNozzleManager
{
    /// <summary>
    /// 取放料控制类
    /// </summary>
    public class TrayManager
    {
        private static TrayManager Instance { get; set; }
        /// <summary>
        ///  上料料盘
        /// </summary>
        public LoadMaterialsTray m_LoadTray { get; private set; }
        /// <summary>
        /// 前上料搬运料盘
        /// </summary>
        public CarryLoadTray m_FrontCarryLoadTray { get; private set; }
        /// <summary>
        /// 后上料搬运料盘
        /// </summary>
        public CarryLoadTray m_BackCarryLoadTray { get; private set; }
        /// <summary>
        /// 前下料搬运料盘
        /// </summary>
        public CarryULoadTray m_FrontCarryULoadTray { get; private set; }
        /// <summary>
        /// 后下料搬运料盘
        /// </summary>
        public CarryULoadTray m_BackCarryULoadTray { get; private set; }
        /// <summary>
        /// OK料盘
        /// </summary>
        public Auto1ULoadTray m_Auto1ULoadTray { get; private set; }
        /// <summary>
        /// NG1料盘
        /// </summary>
        public Auto2ULoadTray m_Auto2ULoadTray { get; private set; }
        /// <summary>
        /// NG2料盘
        /// </summary>
        public Auto3ULoadTray m_Auto3ULoadTray { get; private set; }
        /// <summary>
        /// FIX1料盘
        /// </summary>
        public Fix1ULoadTray m_Fix1ULoadTray { get; private set; }
        /// <summary>
        /// FIX1料盘
        /// </summary>
        public Fix2ULoadTray m_Fix2ULoadTray { get; private set; }
        /// <summary>
        /// FIX1料盘
        /// </summary>
        public Fix3ULoadTray m_Fix3ULoadTray { get; private set; }
        /// <summary>
        /// 前检测
        /// </summary>
        public CheckTray m_FrontCheckTray { get; private set; }
        /// <summary>
        /// 后检测
        /// </summary>
        public CheckTray m_BackCheckTray { get; private set; }
        /// <summary>
        /// 上料吸嘴模组
        /// </summary>
        public NozzleArray m_LoadNozzle { get; private set; }
        /// <summary>
        /// 下料吸嘴模组
        /// </summary>
        public NozzleArray m_ULoadNozzle { get; private set; }
        /// <summary>
        /// 温度盘1
        /// </summary>
        public TempTray m_TempTray1 { get; private set; }
        /// <summary>
        /// 温度盘2
        /// </summary>
        public TempTray m_TempTray2 { get; private set; }
        /// <summary>
        /// 上料旋转
        /// </summary>
        public RotateTray m_LoadRotateTray { get; private set; }
        /// <summary>
        /// 下料旋转
        /// </summary>
        public RotateTray m_ULoadRotateTray { get; private set; }
        /// <summary>
        /// 变量
        /// </summary>
        private VarInteface m_reg = VarInteface.GetInstance();

        public static TrayManager GetInstance()
        {
            if (Instance == null)
            {
                Instance = new TrayManager();

            }
            return Instance;
        }

        private TrayManager()
        {
            Init();
            InitData();
        }
        private void Init()
        {
            m_LoadNozzle = new NozzleArray(true);
            m_ULoadNozzle = new NozzleArray(false);
            m_LoadRotateTray = new RotateTray();
            m_ULoadRotateTray = new RotateTray();
            m_TempTray1 = new TempTray(true);
            m_TempTray2 = new TempTray(false);
            m_LoadTray = new LoadMaterialsTray();
            m_Auto1ULoadTray = new Auto1ULoadTray();
            m_Auto2ULoadTray = new Auto2ULoadTray();
            m_Auto3ULoadTray = new Auto3ULoadTray();
            m_Fix1ULoadTray = new Fix1ULoadTray();
            m_Fix2ULoadTray = new Fix2ULoadTray();
            m_Fix3ULoadTray = new Fix3ULoadTray();
            m_FrontCarryLoadTray = new CarryLoadTray(true);
            m_BackCarryLoadTray = new CarryLoadTray(false);
            m_FrontCarryULoadTray = new CarryULoadTray(true);
            m_BackCarryULoadTray = new CarryULoadTray(false);
            m_FrontCheckTray = new CheckTray();
            m_BackCheckTray = new CheckTray();
        }
        private void InitData()
        {
            InitTrayNozzle();
            InitTray();
            InitTestAndCar();
            InitSortBinData();
            //InitMaterials();
        }
        private void InitTrayNozzle()
        {
            m_LoadNozzle.SetParameter("上料吸嘴", (short)m_reg.GetDValue("吸嘴行数"), (short)m_reg.GetDValue("吸嘴列数"));
            m_ULoadNozzle.SetParameter("下料吸嘴", (short)m_reg.GetDValue("吸嘴行数"), (short)m_reg.GetDValue("吸嘴列数"));
            m_LoadRotateTray.SetParameter("上料旋转模组", (short)m_reg.GetDValue("上料旋转模组行数"), (short)m_reg.GetDValue("上料旋转模组列数"));
            m_ULoadRotateTray.SetParameter("下料旋转模组", (short)m_reg.GetDValue("下料旋转模组行数"), (short)m_reg.GetDValue("下料旋转模组列数"));
        }
        public void InitTray()
        {
            short trayNozzleRowOffset = (short)m_reg.GetDValue("上下料盘吸嘴行偏差");
            m_LoadTray.SetParameter("上料料盘", (short)m_reg.GetDValue("上料料盘行数"), (short)m_reg.GetDValue("上料料盘列数"), trayNozzleRowOffset);
            m_TempTray1.SetParameter("温度盘1", (short)m_reg.GetDValue("温度盘行数"), (short)m_reg.GetDValue("温度盘列数"), trayNozzleRowOffset);
            m_TempTray2.SetParameter("温度盘2", (short)m_reg.GetDValue("温度盘行数"), (short)m_reg.GetDValue("温度盘列数"), trayNozzleRowOffset);

            m_Auto1ULoadTray.SetParameter("Auto1下料盘", (short)m_reg.GetDValue("Auto1下料盘行数"), (short)m_reg.GetDValue("Auto1下料盘列数"), trayNozzleRowOffset);
            m_Auto2ULoadTray.SetParameter("Auto2下料盘", (short)m_reg.GetDValue("Auto2下料盘行数"), (short)m_reg.GetDValue("Auto2下料盘列数"), trayNozzleRowOffset);
            m_Auto3ULoadTray.SetParameter("Auto3下料盘", (short)m_reg.GetDValue("Auto3下料盘行数"), (short)m_reg.GetDValue("Auto3下料盘列数"), trayNozzleRowOffset);

            m_Fix1ULoadTray.SetParameter("Fix1下料盘", (short)m_reg.GetDValue("FIX1下料盘行数"), (short)m_reg.GetDValue("FIX1下料盘列数"), trayNozzleRowOffset);
            m_Fix2ULoadTray.SetParameter("Fix2下料盘", (short)m_reg.GetDValue("FIX2下料盘行数"), (short)m_reg.GetDValue("FIX2下料盘列数"), trayNozzleRowOffset);
            m_Fix3ULoadTray.SetParameter("Fix3下料盘", (short)m_reg.GetDValue("FIX3下料盘行数"), (short)m_reg.GetDValue("FIX3下料盘列数"), trayNozzleRowOffset);
        }
        public void InitTestAndCar()
        {
            short rowCheck = (short)m_reg.GetDValue("检测模组行数");
            short colCheck = (short)m_reg.GetDValue("检测模组列数");
            m_FrontCarryLoadTray.SetParameter("前上料小车", rowCheck, colCheck);
            m_BackCarryLoadTray.SetParameter("后上料小车", rowCheck, colCheck);
            m_FrontCarryULoadTray.SetParameter("前下料小车", rowCheck, colCheck);
            m_BackCarryULoadTray.SetParameter("后下料小车", rowCheck, colCheck);
            m_FrontCheckTray.SetParameter("前检测模组", rowCheck, colCheck);
            m_BackCheckTray.SetParameter("后检测模组", rowCheck, colCheck);
        }

        public void InitSortBinData()
        {
            try
            {
                List<BinSettingGridInfo> _BinSettingInfoList = HandlerInfo.Instance._VarietySettingInfo._BinSettingInfo._OnLineInfo;
                if (_BinSettingInfoList != null && _BinSettingInfoList.Count != 0)
                {
                    m_Auto1ULoadTray._MaterialTestStatus = "";
                    m_Auto2ULoadTray._MaterialTestStatus = "";
                    m_Auto3ULoadTray._MaterialTestStatus = "";
                    m_Fix1ULoadTray._MaterialTestStatus = "";
                    m_Fix2ULoadTray._MaterialTestStatus = "";
                    m_Fix3ULoadTray._MaterialTestStatus = "";
                    for (int col = 0; col < _BinSettingInfoList[0].ColumnData.Count; col++)
                    {
                        if (BinSettingInfo.TryGetValue(_BinSettingInfoList,14, col, out object Auto1))
                        {
                            m_Auto1ULoadTray._MaterialTestStatus += Auto1.ToString() + ",";
                        }
                        if (BinSettingInfo.TryGetValue(_BinSettingInfoList, 15, col, out object Auto2))
                        {
                            m_Auto2ULoadTray._MaterialTestStatus += Auto2.ToString() + ",";
                        }
                        if (BinSettingInfo.TryGetValue(_BinSettingInfoList, 16, col, out object Auto3))
                        {
                            m_Auto3ULoadTray._MaterialTestStatus += Auto3.ToString() + ",";
                        }
                        if (BinSettingInfo.TryGetValue(_BinSettingInfoList, 17, col, out object FIX1))
                        {
                            m_Fix1ULoadTray._MaterialTestStatus += FIX1.ToString() + ",";
                        }
                        if (BinSettingInfo.TryGetValue(_BinSettingInfoList, 18, col, out object FIX2))
                        {
                            m_Fix2ULoadTray._MaterialTestStatus += FIX2.ToString() + ",";
                        }
                        if (BinSettingInfo.TryGetValue(_BinSettingInfoList, 19, col, out object FIX3))
                        {
                            m_Fix3ULoadTray._MaterialTestStatus += FIX3.ToString() + ",";
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("初始化料盘类通道映射参数失败");
                HLog.Instance.WriteLog_MaterialInfoError("初始化料盘类通道映射参数失败", ex);
            }
            
        }

        public void InitMaterials()
        {
            m_LoadTray.InitializeStorage();
            m_TempTray1.InitializeStorage();
            m_TempTray2.InitializeStorage();
            m_Auto1ULoadTray.InitializeStorage();
            m_Auto2ULoadTray.InitializeStorage();
            m_Auto3ULoadTray.InitializeStorage();
            m_Fix1ULoadTray.InitializeStorage();
            m_Fix2ULoadTray.InitializeStorage();
            m_Fix3ULoadTray.InitializeStorage();


            m_FrontCarryLoadTray.InitializeStorage();
            m_BackCarryLoadTray.InitializeStorage();
            m_FrontCarryULoadTray.InitializeStorage();
            m_BackCarryULoadTray.InitializeStorage();
            m_FrontCheckTray.InitializeStorage();
            m_BackCheckTray.InitializeStorage();

            m_LoadNozzle.InitializeStorage();
            m_ULoadNozzle.InitializeStorage();
            m_LoadRotateTray.InitializeStorage();
            m_ULoadRotateTray.InitializeStorage();
        }
    }
}
