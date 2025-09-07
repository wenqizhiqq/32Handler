using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI.诊断.Control
{
    public partial class DiagnosisView : UserControl,NLanguage.ILangChanged
    {
        private string[] _TabPageName = { "上料臂", "下料臂", "测试区域" };
        public DiagnosisView()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
            Init();
        }
        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.诊断", this);

            LanguageCHanged();
        }

        private void LanguageCHanged()
        {
            for (int tabPageIndex = 0; tabPageIndex < tabControl1.TabPages.Count && tabPageIndex < _TabPageName.Length; tabPageIndex++)
            {
                tabControl1.TabPages[tabPageIndex].Text = GetResxString(_TabPageName[tabPageIndex]);
            }
        }

        private string GetResxString(string key)
        {
            return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(), "Language.诊断", GetType().Name, key);
        }


        private void Init()
        {
            LanguageCHanged();
            diag_LoadULoadArm_LoadArm.InitTrayRadioBtn(DiagnosisView_ArmType.LoadArm);
            diag_LoadULoadArm_ULoadArm.InitTrayRadioBtn(DiagnosisView_ArmType.ULoadArm);
        }
    }

   

}
