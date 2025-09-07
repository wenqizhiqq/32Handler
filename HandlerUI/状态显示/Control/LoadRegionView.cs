using System.Windows.Forms;
using HandlerData.TrayNozzleManager;
using HandlerData.FileOperation;


namespace HandlerUI.状态显示.Control
{
    public partial class LoadRegionView : UserControl, NLanguage.ILangChanged
    {
        /// <summary>
        ///  0 上料 1 清洁 2 温度
        /// </summary>
        private short[] _TrayRow = new short[3];
        private short[] _TrayCol = new short[3];
        public LoadRegionView()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
            InitData();
            RegisterTrayMaterialChangedEvent();
            UpdateTrayName();
        }
        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.状态显示", this);
            UpdateTrayName();
        }
        private string GetResxString(string key)
        {
            return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(), "Language.状态显示", GetType().Name, key);
        }
        private void InitData()
        {
            short[] TrayRow = new short[3];
            short[] TrayCol = new short[3];
            GetAllRowCol(ref TrayRow, ref TrayCol);

            for (int i = 0; i < TrayRow.Length; i++)
            {
                if (TrayRow[i] != _TrayRow[i] || TrayCol[i] != _TrayCol[i])
                {
                    _TrayRow = TrayRow;
                    _TrayCol = TrayCol;
                    InitUI();
                    return;
                }
            }
        }
        private void InitUI()
        {
            trayView_Load.SetParameter(GetResxString("上料料盘"), _TrayRow[0], _TrayCol[0], true);
            trayView_Clean.SetParameter(GetResxString("清洁盘"), _TrayRow[1], _TrayCol[1]);
            trayView_TempTray1.SetParameter(GetResxString("加热盘1"), _TrayRow[2], _TrayCol[2]);
            trayView_TempTray2.SetParameter(GetResxString("加热盘2"), _TrayRow[2], _TrayCol[2]);
            trayView_LoadNozzleArray.SetParameter(GetResxString("上料吸嘴"), 2, 4);
            trayView_LoadRotate.SetParameter(GetResxString("上料旋转模组"), 2, 4);
        }
        private void GetAllRowCol(ref short[] TrayRow, ref short[] TrayCol)
        {
            ///上料
            TrayRow[0] = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._LoadTray._TrayTypeInfo._TrayRow;
            TrayCol[0] = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._LoadTray._TrayTypeInfo._TrayCol;
            //清洁
            TrayRow[1] = HandlerInfo.Instance._VarietySettingInfo._TestCleanInfo._CleanTrayParam._TrayRow;
            TrayCol[1] = HandlerInfo.Instance._VarietySettingInfo._TestCleanInfo._CleanTrayParam._TrayCol;
            //温度
            TrayRow[2] = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._HeatRefrigeraPanel._TrayRow;
            TrayCol[2] = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._HeatRefrigeraPanel._TrayCol;
        }
        public void UpdateTrayName()
        {
            InitData();
            trayView_Load.UpdateTrayName(GetResxString("上料料盘"));
            trayView_Clean.UpdateTrayName(GetResxString("清洁盘"));
            trayView_TempTray1.UpdateTrayName(GetResxString("加热盘1"));
            trayView_TempTray2.UpdateTrayName(GetResxString("加热盘2"));
            trayView_LoadNozzleArray.UpdateTrayName(GetResxString("上料吸嘴"));
            trayView_LoadRotate.UpdateTrayName(GetResxString("上料旋转模组"));
        }

        private void RegisterTrayMaterialChangedEvent()
        {
            trayView_Load.SetMaterialSource(TrayManager.GetInstance().m_LoadTray);
            trayView_TempTray1.SetMaterialSource(TrayManager.GetInstance().m_TempTray1);
            trayView_TempTray2.SetMaterialSource(TrayManager.GetInstance().m_TempTray2);
            trayView_LoadRotate.SetMaterialSource(TrayManager.GetInstance().m_LoadRotateTray);
            trayView_LoadNozzleArray.SetMaterialSource(TrayManager.GetInstance().m_LoadNozzle);


            //TrayManager.GetInstance().m_LoadTray.RegisterMaterialsChanged(trayView_Load.OnMaterialsChanged);
            //TrayManager.GetInstance().m_TempTray1.RegisterMaterialsChanged(trayView_TempTray1.OnMaterialsChanged);
            //TrayManager.GetInstance().m_TempTray2.RegisterMaterialsChanged(trayView_TempTray2.OnMaterialsChanged);
            //TrayManager.GetInstance().m_LoadRotateTray.RegisterMaterialsChanged(trayView_LoadRotate.OnMaterialsChanged);
            //TrayManager.GetInstance().m_LoadNozzle.RegisterNozzleMaterialsChanged(trayView_LoadNozzleArray.OnMaterialsChanged);
            //trayView_Load.RegistMaterialsDeleteOrInsertEvent(TrayManager.GetInstance().m_LoadTray.OnMaterialsDeleteOrInsert);

        }
    }
}
