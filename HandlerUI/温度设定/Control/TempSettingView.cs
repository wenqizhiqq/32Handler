using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI.温度设定.Control
{
    public partial class TempSettingView : UserControl, NLanguage.ILangChanged
    {
        public TempSettingView()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
        }
        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.温度设定", this);
        }
    }
}
