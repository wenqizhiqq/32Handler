using EW.Hanlder.Common.Commons;
using HandlerData.FileOperation;
using Sunny.UI;
using System;
using System.Windows.Forms;

namespace HandlerUI.单元设定.Control
{
    public partial class CarryCarView : UserControl,NLanguage.ILangChanged
    {
        private string[] _TabPageName = { "上料", "下料" };
        public CarryCarView()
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

        private void LanguageCHanged()
        {
            for (int tabPageIndex= 0; tabPageIndex < tabControl1.TabPages.Count && tabPageIndex < _TabPageName.Length; tabPageIndex++)
            {
                tabControl1.TabPages[tabPageIndex].Text = GetResxString(_TabPageName[tabPageIndex]);
            }
        }

        private string GetResxString(string key)
        {
            return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(), "Language.单元设定", GetType().Name, key);
        }

        private void InitData()
        {
            carryCarSingleView1.SetData(HandlerInfo.Instance._UnitSetInfo._CarryCarInfo._InCar);
            carryCarSingleView2.SetData(HandlerInfo.Instance._UnitSetInfo._CarryCarInfo._OutCar);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            HandlerInfo.Instance._UnitSetInfo._CarryCarInfo._InCar = carryCarSingleView1.GetData();
            HandlerInfo.Instance._UnitSetInfo._CarryCarInfo._OutCar = carryCarSingleView2.GetData();
            HandlerInfo.Instance.SaveUnitSetInfo();

  
        }
    }
}
