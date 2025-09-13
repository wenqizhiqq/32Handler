using EW.Hanlder.Common.Commons;
using EW.Hanlder.Common.Configs;
using EW.Hanlder.Common.EventHands;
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
            InitData();
            LoadInfo();
            button_check_dir.Click += Button_check_dir_Click;
        }

        private void Button_check_dir_Click(object sender, EventArgs e)
        {
            try
            {
                System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();

                if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
                {
                    string str_path = folderBrowserDialog1.SelectedPath;
                    this.txt_log_path.Text = str_path;
                   // ConfigsManager._FilePath = str_path;
                    //EventHandHelper.Instance.SetFilePath(str_path);
                    IniConfigHelper.Instance.WriteValue(ConfigsManager._LogSavePath, ConfigsManager._Parameter_Section, ConfigsManager._Parameter_Key, str_path);
                }
            }
            catch (Exception ex)
            {

            }
        }

        public void LoadInfo()
        {
            try
            {
                var logFile = IniConfigHelper.Instance.ReadValue(ConfigsManager._LogSavePath, ConfigsManager._Parameter_Section, ConfigsManager._Parameter_Key);
                txt_log_path.Text = logFile;
                //EventHandHelper.Instance.SetFilePath(logFile);
            }
            catch (Exception ex)
            { }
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
