using EW.Hanlder.Common.Commons;
using HandlerData.UIData;
using HandlerUI.UIOperation;
using System.Windows.Forms;

namespace HandlerUI.单元设定.Control
{
    public partial class LoadULoadArmSingleView : UserControl, NLanguage.ILangChanged
    {
        public LoadULoadArmSingleView()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
            TextBoxKeyPressHelper.Instance.ProcessControlsRecursive(this);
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

        public ArmInfo GetData()
        {
            ArmInfo info = new ArmInfo();
            UICommon.SaveDataFromControls(info,this);
            return info;
        }

        public void SetData(ArmInfo info)
        {
            UICommon.LoadDataToControls(info, this);
        }
    }
}
