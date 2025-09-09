using EW.Hanlder.Common.Commons;
using HandlerData.FileOperation;
using HandlerData.UIData;
using HandlerUI.UIOperation;
using System;
using System.Windows.Forms;

namespace HandlerUI.单元设定.Control
{
    public partial class TestArmSetView : UserControl, NLanguage.ILangChanged
    {
        public TestArmSetView()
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

        public void InitData()
        {
            TestArmSetInfo info = HandlerInfo.Instance._UnitSetInfo._TestArmSetInfo;
            UICommon.LoadDataToControls(info,this);
        }

        private  void button1_Click(object sender, EventArgs e)
        {
            TestArmSetInfo info = new TestArmSetInfo();
            UICommon.SaveDataFromControls(info,this);
            HandlerInfo.Instance._UnitSetInfo._TestArmSetInfo = info;
            HandlerInfo.Instance.SaveUnitSetInfo();
        }
    }
}
