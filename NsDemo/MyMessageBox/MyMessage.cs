using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NsDemo.MyMessageBox
{
    public partial class MyMessage : Form,NLanguage.ILangChanged
    {
        public static MyMessage Instance { get { return _Instance; } }
        private static readonly MyMessage _Instance = new MyMessage();
        private string[] _btnName = new string[] { "重试", "忽略" };
        private string btnNameLange = "";
        private MessageBox_Tray_Nozzle _Tray_Nozzle;
        private MyDialogResult _Result = MyDialogResult.NONE;
        private MyMessageBtnType _BtnType;
        private MyMessage()
        {
            InitializeComponent();
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            init();
        }

        private void init()
        {
            _Tray_Nozzle = new MessageBox_Tray_Nozzle();
            _Tray_Nozzle.SetCallBack(GetDialogResult);
            this.Controls.Add(this._Tray_Nozzle);
            _Tray_Nozzle.Dock = DockStyle.Fill;
            NLanguage.LanguageHelper.Instance.AddControl(this);
        }

        public MyDialogResult ShowDialog(string msg, List<string> NgPos, MyMessageType TrayNozzleType, MyMessageBtnType btnType )
        {
            _BtnType = btnType; 
            string Msg = GetResxString(msg); //所有弹窗内容要在资源文件配置,实现多语言切换
            string btnName = InitBtnName(btnType);
            _Tray_Nozzle.Init(Msg, TrayNozzleType, btnName, NgPos);
            base.ShowDialog();
            return _Result;
        }
        private  string InitBtnName(MyMessageBtnType btnType)
        {
            btnNameLange = "";
            if (btnType == MyMessageBtnType.Retry)
            {
                btnNameLange += GetResxString("重试");
            }
            else if(btnType == MyMessageBtnType.Cancel)
            {
                btnNameLange += GetResxString("忽略");
            }
            else if (btnType == MyMessageBtnType.RetryAndCancel)
            {
                btnNameLange += GetResxString("重试") + ",";
                btnNameLange += GetResxString("忽略");
            }
            return btnNameLange;
        }
        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language", this);
        }
        private string GetResxString(string key)
        {
            return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(),
                "Language", GetType().Name, key);
        }

        private void GetDialogResult(string result)
        {
            if (_BtnType == MyMessageBtnType .Retry)
            {
                this._Result = MyDialogResult.Retry;
            }
            else if (_BtnType == MyMessageBtnType.Cancel)
            {
                this._Result = MyDialogResult.Cancel;
            }
            else 
            {
                string[] list = btnNameLange.Split(',');
                for (int i = 0; i < list.Count(); i++)
                {
                    if (result == list[i])
                    {
                        this._Result = i == 0 ? MyDialogResult.Retry : MyDialogResult.Cancel;
                        break;
                    }
                }
            }
            this.Hide();
        }

        private void MyMessage_FormClosed(object sender, FormClosedEventArgs e)
        {
            this._Result = MyDialogResult.Cancel;
            this.Hide();
        }
    }
}
