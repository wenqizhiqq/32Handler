using EW.Hanlder.Common.Commons;
using HandlerData.FileOperation;
using HandlerLog;
using HandlerUI.UIOperation;
using System;
using System.Windows.Forms;

namespace HandlerUI.品种设定.Control
{
    public partial class BinYieldCardControlView : UserControl, NLanguage.ILangChanged
    {
        public BinYieldCardControlView()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
            InitData();
            TextBoxKeyPressHelper.Instance.ProcessControlsRecursive(this);
        }
        private void InitData()
        {
            UICommon.LoadDataToControls(HandlerInfo.Instance._VarietySettingInfo._BinYieldCardControlInfo, this);
        }
        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.品种设定", this);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            UICommon.SaveDataFromControls(HandlerInfo.Instance._VarietySettingInfo._BinYieldCardControlInfo, this);
            HandlerInfo.Instance.SaveVarietySettingInfo();
            HLog.Instance.WriteLogUI($" 点击了 Bin良率卡控 应用 按钮");
        }

    }
}
