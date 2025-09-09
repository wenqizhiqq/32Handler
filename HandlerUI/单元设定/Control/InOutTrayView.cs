using EW.Hanlder.Common.Commons;
using HandlerData.FileOperation;
using HandlerData.UIData;
using HandlerUI.UIOperation;
using System;
using System.Windows.Forms;

namespace HandlerUI.单元设定.Control
{
    public partial class InOutTrayView : UserControl, NLanguage.ILangChanged
    {
        public string[] _ChangeTrayType { get; set; } = { "Manual", "Auto" };
        public InOutTrayView()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
            Init();
            InitData();

            TextBoxKeyPressHelper.Instance.ProcessControlsRecursive(groupBox3);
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

        private void Init()
        {
            for (int i = 0; i < _ChangeTrayType.Length; i++)
            {
                comboBox1.Items.Add(_ChangeTrayType[i]);
                comboBox2.Items.Add(_ChangeTrayType[i]);
                comboBox3.Items.Add(_ChangeTrayType[i]);
                comboBox4.Items.Add(_ChangeTrayType[i]);
            }
        }

        private void InitData()
        {
            InOutTrayInfo info = HandlerInfo.Instance._UnitSetInfo._InOutTrayInfo;
            UICommon.LoadDataToControls(info,this);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            InOutTrayInfo info = new InOutTrayInfo();
            UICommon.SaveDataFromControls(info,this);

            HandlerInfo.Instance._UnitSetInfo._InOutTrayInfo = info;
            HandlerInfo.Instance.SaveUnitSetInfo();
        }
    }
}
