using HandlerData.UIData;
using HandlerUI.UIOperation;
using System.Windows.Forms;

namespace HandlerUI.单元设定.Control
{
    public partial class CarryCarSingleView : UserControl,NLanguage.ILangChanged
    {
        public CarryCarSingleView()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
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
        public void SetData(CarryCarSingleInfo info)
        {
            UICommon.LoadDataToControls(info,this);
        }

        public CarryCarSingleInfo GetData()
        {
            CarryCarSingleInfo  info = new CarryCarSingleInfo();
            UICommon.SaveDataFromControls(info,this);
            return info;
        }
    }
}
