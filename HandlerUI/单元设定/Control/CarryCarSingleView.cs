using EW.Hanlder.Common.Commons;
using HandlerData.UIData;
using HandlerUI.UIOperation;
using NLog;
using System;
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

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBoxKeyPressHelper.Instance.TextBox_NumberKeyPress(sender, e);
            //try
            //{
            //    if (!(sender is TextBox textBox) || textBox.Tag == null)
            //    {
            //        return;
            //    }
            //    string tagVal = Convert.ToString(textBox.Tag);
            //    switch (tagVal)
            //    {
            //        case "_ShakeNum":
            //            TextBoxKeyPressHelper.TextBox_NumberKeyPress(sender, e);
            //            break;
            //        default: //_AftShakeWaitTime
            //            TextBoxKeyPressHelper.TextBox_NumberKeyPress(sender, e);
            //            break;
            //    }
              
            //}
            //catch (System.Exception ex)
            //{
            //    Log.WriteLine("textBox1_KeyPress发生异常，Exception:{0}", Log.Error, ex.Message);
            //}
           
        }
    }
}
