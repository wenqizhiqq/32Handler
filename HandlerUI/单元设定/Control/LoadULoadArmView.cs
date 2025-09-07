using HandlerData.FileOperation;
using HandlerData.UIData;
using System;
using System.Windows.Forms;

namespace HandlerUI.单元设定.Control
{
    public partial class LoadULoadArmView : UserControl,NLanguage.ILangChanged
    {
        private string[] _TabPageName = { "上料", "下料" };
        public LoadULoadArmView()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
            InitData();
        }
        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.单元设定", this);
            LanguageCHanged();
        }
        private string GetResxString(string key)
        {
            return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(), "Language.单元设定", GetType().Name, key);
        }
        private void LanguageCHanged()
        {
            for (int tabPageIndex = 0; tabPageIndex < tabControl1.TabPages.Count && tabPageIndex < _TabPageName.Length; tabPageIndex++)
            {
                tabControl1.TabPages[tabPageIndex].Text = GetResxString(_TabPageName[tabPageIndex]);
            }
        }
        private void button_Ok_Click(object sender, EventArgs e)
        {
            LoadULoadArmInfo info = new LoadULoadArmInfo();
            info._LoadArmInfo = loadULoadArmView_Load.GetData();
            info._ULoadArmInfo = loadULoadArmView_ULoad.GetData();
            HandlerInfo.Instance._UnitSetInfo._LoadULoadArmInfo = info;
            HandlerInfo.Instance.SaveUnitSetInfo();
        }

        private void InitData()
        {
            loadULoadArmView_Load.SetData(HandlerInfo.Instance._UnitSetInfo._LoadULoadArmInfo._LoadArmInfo);
            loadULoadArmView_ULoad.SetData(HandlerInfo.Instance._UnitSetInfo._LoadULoadArmInfo._ULoadArmInfo);
            LanguageCHanged();
        }
    }
}
