using EW.Hanlder.Common.Commons;
using HandlerData.FileOperation;
using HandlerData.UIData;
using HandlerUI.UIOperation;
using System;
using System.Windows.Forms;

namespace HandlerUI.单元设定.Control
{
    public partial class TrayConveyView : UserControl, NLanguage.ILangChanged
    {
        public TrayConveyView()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
            InitData();
            TextBoxKeyPressHelper.Instance.ProcessControlsRecursive(groupBox1);
        }

        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.单元设定", this);
            //LanguageCHanged();
        }

        private string GetResxString(string key)
        {
            return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(), "Language.单元设定", GetType().Name, key);
        }

        private void InitData()
        {
            TrayConveyInfo info = HandlerInfo.Instance._UnitSetInfo._TrayConveyInfo;
            UICommon.LoadDataToControls(info, this);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TrayConveyInfo info = new TrayConveyInfo();
            UICommon.SaveDataFromControls(info, this);
            HandlerInfo.Instance._UnitSetInfo._TrayConveyInfo = info;
            HandlerInfo.Instance.SaveUnitSetInfo();

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBoxKeyPressHelper.Instance.TextBox_NumberKeyPress(sender, e);
        }
    }
}
