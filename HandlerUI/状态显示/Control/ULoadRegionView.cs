using System;
using System.Windows.Forms;
using HandlerData.TrayNozzleManager;
using HandlerData.FileOperation;
using HandlerLog;

namespace HandlerUI.状态显示.Control
{
    public partial class ULoadRegionView : UserControl,NLanguage.ILangChanged
    {
        /// <summary>
        /// 行  OK  NG1  NG2  FIX1  FIX2  FIX3
        /// </summary>
        public short[] _TrayRow { get; set; }
        /// <summary>
        /// 列  OK  NG1  NG2  FIX1  FIX2  FIX3
        /// </summary>
        public short[] _TrayCol { get; set; }
        public ULoadRegionView()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
            IsUpdate();
            RegisterTrayMaterialChangedEvent();
        }
        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.状态显示", this);
            UpdateTrayName();
        }

        private void UpdateTrayName()
        {
            trayView_UloadNozzleArray.UpdateTrayName(GetResxString("下料吸嘴"));
            trayView_UloadRotate.UpdateTrayName(GetResxString("下料旋转模组"));
        }

        private string GetResxString(string key)
        {
            return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(), "Language.状态显示", GetType().Name, key);
        }
        private void InitUI()
        {
            trayView_OK.SetParameter("Auto1", _TrayRow[0], _TrayCol[0]);
            trayView_NG1.SetParameter("Auto2", _TrayRow[1], _TrayCol[1]);
            trayView_NG2.SetParameter("Auto3", _TrayRow[2], _TrayCol[2]);
            trayView_Fix1.SetParameter("Fix1", _TrayRow[3], _TrayCol[3]);
            trayView_Fix2.SetParameter("Fix2", _TrayRow[4], _TrayCol[4]);
            trayView_Fix3.SetParameter("Fix3", _TrayRow[5], _TrayCol[5]);
            trayView_UloadNozzleArray.SetParameter(GetResxString("下料吸嘴"), 2, 4);
            trayView_UloadRotate.SetParameter(GetResxString("下料旋转模组"), 2, 4);

        }

        public void IsUpdate()
        {
            short[] TrayRow = new short[6];
            short[] TrayCol = new short[6];
            GetAllRowCol(ref TrayRow, ref TrayCol);
            for (int i = 0; i < TrayRow.Length; i++)
            {
                if (_TrayRow == null || _TrayCol == null)
                {
                    _TrayRow = TrayRow;
                    _TrayCol = TrayCol;
                    InitUI();//发现行列变动重新初始化
                    return;
                }
                else if (TrayRow[i] != _TrayRow[i] || TrayCol[i] != _TrayCol[i])
                {
                    _TrayRow = TrayRow;
                    _TrayCol = TrayCol;
                    InitUI();//发现行列变动重新初始化
                    return;
                }
            }
        }

        private void GetAllRowCol(ref short[] TrayRow,ref short[] TrayCol)
        {
            try
            {
                //OK
                TrayRow[0] = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Auto1Tray._TrayTypeInfo._TrayRow;
                TrayCol[0] = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Auto1Tray._TrayTypeInfo._TrayCol;
                //NG1
                TrayRow[1] = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Auto2Tray._TrayTypeInfo._TrayRow;
                TrayCol[1] = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Auto2Tray._TrayTypeInfo._TrayCol;
                //NG2
                TrayRow[2] = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Auto3Tray._TrayTypeInfo._TrayRow;
                TrayCol[2] = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Auto3Tray._TrayTypeInfo._TrayCol;
                //FIX1
                TrayRow[3] = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Fix1Tray._TrayTypeInfo._TrayRow;
                TrayCol[3] = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Fix1Tray._TrayTypeInfo._TrayCol;
                //FIX2
                TrayRow[4] = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Fix2Tray._TrayTypeInfo._TrayRow;
                TrayCol[4] = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Fix2Tray._TrayTypeInfo._TrayCol;
                //FIX3
                TrayRow[5] = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Fix3Tray._TrayTypeInfo._TrayRow;
                TrayCol[5] = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Fix3Tray._TrayTypeInfo._TrayCol;
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error("下料区域料盘状态显示界面获取行列异常", ex);
            }
        }

        private void RegisterTrayMaterialChangedEvent()
        {
            trayView_OK.SetMaterialSource(TrayManager.GetInstance().m_Auto1ULoadTray);
            trayView_NG1.SetMaterialSource(TrayManager.GetInstance().m_Auto2ULoadTray);
            trayView_NG2.SetMaterialSource(TrayManager.GetInstance().m_Auto3ULoadTray);
            trayView_Fix1.SetMaterialSource(TrayManager.GetInstance().m_Fix1ULoadTray);
            trayView_Fix2.SetMaterialSource(TrayManager.GetInstance().m_Fix2ULoadTray);
            trayView_Fix3.SetMaterialSource(TrayManager.GetInstance().m_Fix3ULoadTray);
            trayView_UloadNozzleArray.SetMaterialSource(TrayManager.GetInstance().m_ULoadNozzle);
            trayView_UloadRotate.SetMaterialSource(TrayManager.GetInstance().m_ULoadRotateTray);
            //TrayManager.GetInstance().m_OKULoadTray.RegisterMaterialsChanged(trayView_OK.OnMaterialsChanged);
            //TrayManager.GetInstance().m_Auto2ULoadTray.RegisterMaterialsChanged(trayView_NG1.OnMaterialsChanged);
            //TrayManager.GetInstance().m_Auto3ULoadTray.RegisterMaterialsChanged(trayView_NG2.OnMaterialsChanged);
            //TrayManager.GetInstance().m_Fix1ULoadTray.RegisterMaterialsChanged(trayView_Fix1.OnMaterialsChanged);
            //TrayManager.GetInstance().m_Fix2ULoadTray.RegisterMaterialsChanged(trayView_Fix2.OnMaterialsChanged);
            //TrayManager.GetInstance().m_Fix3ULoadTray.RegisterMaterialsChanged(trayView_Fix3.OnMaterialsChanged);
            //TrayManager.GetInstance().m_ULoadNozzle.RegisterNozzleMaterialsChanged(trayView_UloadNozzleArray.OnMaterialsChanged);

        }
    }
}
