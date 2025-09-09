using EW.Hanlder.Common.Commons;
using HandlerData.FileOperation;
using HandlerData.UIData;
using HandlerLog;
using HandlerUI.UIOperation;
using NVarConfig;
using System;
using System.Windows.Forms;

namespace HandlerUI.维护配置.Control
{
    public partial class SafetySettingsView : UserControl, NLanguage.ILangChanged
    {
        public SafetySettingsView()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
            //InitData();
        }
        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.维护配置", this);
        }
        private void InitData()
        {
            SafetySettingsInfo info = HandlerInfo.Instance._DiagnosisInfo._SafetySettingsInfo;
            UICommon.LoadDataToControls(info, this);
        }
        private void button_OK_Click(object sender, EventArgs e)
        {
            UICommon.SaveDataFromControls(HandlerInfo.Instance._DiagnosisInfo._SafetySettingsInfo, this);
            HandlerInfo.Instance.SaveDiagnosisInfo();
            HLog.Instance.WriteLogUI($"用户:[{VarInteface.GetInstance().GetCValue("登录用户名称")}] 点击了 安全设定的 应用 按钮");
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBoxKeyPressHelper.Instance.TextBox_NumberKeyPress(sender, e);
        }
    }
}
