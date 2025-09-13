using EW.Hanlder.Common.Commons;
using HandlerData.FileOperation;
using HandlerLog;
using HandlerUI.UIOperation;
using NVarConfig;
using System;
using System.Windows.Forms;

namespace HandlerUI.设定模式.Control
{
    public partial class ModeSettingView : UserControl, NLanguage.ILangChanged
    {
        private string[] _WorkModel = {"正常模式", "练习模式", "空跑模式1", "空跑模式2", "清除模式", "维护模式" };
        public ModeSettingView()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
            InitData();
        }
        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.设定模式", this);
            int index = comboBox1.SelectedIndex;
            InitData();
            comboBox1.SelectedIndex = index;   
        }
        private string GetResxString(string key)
        {
            return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(), "Language.设定模式", GetType().Name, key);
        }
        private void InitData()
        {
            comboBox1.Items.Clear();
            foreach (var model in _WorkModel)
            {
                comboBox1.Items.Add(GetResxString(model));
            }
            UICommon.LoadDataToControls(HandlerInfo.Instance._ModeSettingInfo, this);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            UICommon.SaveDataFromControls(HandlerInfo.Instance._ModeSettingInfo, this);
            HandlerInfo.Instance.SaveModeSettingInfo();
            HLog.Instance.WriteLogUI($"点击了 模式设定 应用 按钮");

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBoxKeyPressHelper.Instance.TextBox_NumberKeyPress(sender, e); 
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBoxKeyPressHelper.Instance.TextBox_Decimal_KeyPress(sender, e);
        }
    }
}
