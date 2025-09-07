using System.Windows.Forms;
using HandlerData.TrayNozzleManager;
using HandlerData.FileOperation;


namespace HandlerUI.状态显示.Control
{
    public partial class TestRegionView : UserControl, NLanguage.ILangChanged
    {
        public short _Car_Test_Row { get; set; }
        public short _Car_Test_Col { get; set; }

        public TestRegionView()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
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
        private void InitUI()
        {
            trayView_FrontInCar.SetParameter(GetResxString("前上料小车"), _Car_Test_Row, _Car_Test_Col);
            trayView_BackInCar.SetParameter(GetResxString("后上料小车"), _Car_Test_Row, _Car_Test_Col);

            trayView_FrontTest.SetParameter(GetResxString("前检测"), _Car_Test_Row, _Car_Test_Col);
            trayView_BackTest.SetParameter(GetResxString("后检测"), _Car_Test_Row, _Car_Test_Col);

            trayView_FrontOutCar.SetParameter(GetResxString("前下料小车"), _Car_Test_Row, _Car_Test_Col);
            trayView_BackOutCar.SetParameter(GetResxString("后下料小车"), _Car_Test_Row, _Car_Test_Col);
        }

        public void UpdateTrayName()
        {
            short row = HandlerInfo.Instance._VarietySettingInfo._TestMode._TestRow;
            short col = HandlerInfo.Instance._VarietySettingInfo._TestMode._TestCol;
            if (row != _Car_Test_Row || col != _Car_Test_Col)
            {
                _Car_Test_Row = row;
                _Car_Test_Col = col;
                InitUI();
                return;
            }
            trayView_FrontInCar.UpdateTrayName(GetResxString("前上料小车"));
            trayView_BackInCar.UpdateTrayName(GetResxString("后上料小车"));
            trayView_FrontTest.UpdateTrayName(GetResxString("前检测"));
            trayView_BackTest.UpdateTrayName(GetResxString("后检测"));
            trayView_FrontOutCar.UpdateTrayName(GetResxString("前下料小车"));
            trayView_BackOutCar.UpdateTrayName(GetResxString("后下料小车"));
        }

        private void RegisterTrayMaterialChangedEvent()
        {
            trayView_FrontInCar.SetMaterialSource(TrayManager.GetInstance().m_FrontCarryLoadTray);
            trayView_BackInCar.SetMaterialSource(TrayManager.GetInstance().m_BackCarryLoadTray);
            trayView_FrontTest.SetMaterialSource(TrayManager.GetInstance().m_FrontCheckTray);
            trayView_BackTest.SetMaterialSource(TrayManager.GetInstance().m_BackCheckTray);
            trayView_FrontOutCar.SetMaterialSource(TrayManager.GetInstance().m_FrontCarryULoadTray);
            trayView_BackOutCar.SetMaterialSource(TrayManager.GetInstance().m_BackCarryULoadTray);


            //TrayManager.GetInstance().m_FrontCarryLoadTray.RegisterMaterialsChanged(trayView_FrontInCar.OnMaterialsChanged);
            //TrayManager.GetInstance().m_BackCarryLoadTray.RegisterMaterialsChanged(trayView_BackInCar.OnMaterialsChanged);

            //TrayManager.GetInstance().m_FrontCheckTray.RegisterMaterialsChanged(trayView_FrontTest.OnMaterialsChanged);
            //TrayManager.GetInstance().m_BackCheckTray.RegisterMaterialsChanged(trayView_BackTest.OnMaterialsChanged);

            //TrayManager.GetInstance().m_FrontCarryULoadTray.RegisterMaterialsChanged(trayView_FrontOutCar.OnMaterialsChanged);
            //TrayManager.GetInstance().m_BackCarryULoadTray.RegisterMaterialsChanged(trayView_BackOutCar.OnMaterialsChanged);
        }
    }
}
