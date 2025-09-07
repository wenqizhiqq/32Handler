using HandlerLog;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NsDemo.MyMessageBox
{
    public partial class MyMessageBox_Tray : Form/*,NLanguage.ILangChanged*/
    {
        private string _msg;
        private List<string> _NgPos;
        private string[] _btnText;
        public string Result { get; private set; }
        public MyMessageBox_Tray()
        {
            InitializeComponent();
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ControlBox = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            //NLanguage.LanguageHelper.Instance.AddControl(this);
        }

        //void ILangChanged.SetLanguage(string lang)
        //{
        //    NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language", this);
        //}

        public string  ShowDialog(string msg, List<string> NgPos, string[] btnText)
        {
            _btnText = btnText;
            _msg = msg;
            _NgPos = NgPos;
            label_msg.Text = msg;
            HLog.Instance.WriteLog_MaterialInfo("料盘弹窗：" + msg);
            init();
            base.Show();
            return Result;
        }

        private void init()
        {
            foreach (string n in _NgPos) 
            {
                setBtnStatusById(n);
            }
            if (_btnText.Count() > 0) 
                button1.Text = _btnText[0];

            if (_btnText.Count() > 1)
                button2.Text = _btnText[1];
            else
                button2.Visible = false;
            if (_btnText.Count() > 2)
                button3.Text = _btnText[2];
            else
                button3.Visible = false;
        }
        private void setBtnStatusById(string id)
        {
            foreach (var item in flowLayoutPanel1.Controls) 
            {
                if (item is Button)
                {
                    Button button = (Button)item;
                    if (button.Text == id)
                    {
                        button.BackColor = Color.Red;
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Result = button1.Text;
            HLog.Instance.WriteLog_MaterialInfo("料盘弹窗： 用户点击了：" + Result);
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Result = button2.Text;
            HLog.Instance.WriteLog_MaterialInfo("料盘弹窗： 用户点击了：" + Result);

            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Result = button3.Text;
            HLog.Instance.WriteLog_MaterialInfo("料盘弹窗： 用户点击了：" + Result);
            this.Hide();
        }
    }
}
