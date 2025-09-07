using NVarConfig;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace NsDemo.MyMessageBox
{
    public partial class MessageBox_Tray_Nozzle : UserControl
    {
        public delegate void ReturnResult(string CheckBtnName);
        private event ReturnResult _ReturnResult;
        private short _Row { get; set; }
        private short _Col { get; set; }

        private VarInteface m_reg = VarInteface.GetInstance();

        private string[] _stringNozzle = new string[] {"1", "5", "2", "6", "3", "7", "4", "8", };
        private string[] _stringTray = new string[] {"1", "9", "2", "10", "3", "11", "4", "12", "5", "13", "6", "14", "7", "15", "8", "16"};
        public string result;
        private Padding _borderPadding = new Padding();
        private short _BtnHeight = 50;
        private short _BtnWidth = 50;
        private Timer _timer = new Timer();
        private List<Button> _NgBtn = new List<Button>();
        public MessageBox_Tray_Nozzle()
        {
            InitializeComponent();
            this.BackColor = Color.White;
            _timer.Interval = 500;
            _timer.Tick += Timer_Tick;
        }

        public void Init(string Msg,MyMessageType TrayType, string btnName,List<string> NgPos)
        {
            _timer.Start();
            label1.Text = Msg;
            _NgBtn.Clear();
            flowLayoutPanel1.Controls.Clear();
            if (TrayType == MyMessageType.TRAY)
            {
                _Row = (short)m_reg.GetDValue("检测模组行数");
                _Col = (short)m_reg.GetDValue("检测模组列数");
            }
            else if (TrayType == MyMessageType.NOZZLE)
            {
                _Row = (short)m_reg.GetDValue("吸嘴行数");
                _Col = (short)m_reg.GetDValue("吸嘴列数");
            }

            InitFlowLayoutPanel1(TrayType);
            InitFlowLayoutPanel2(btnName);
            InitBtnColor(NgPos);
        }
        /// <summary>
        /// 初始化左侧状态显示
        /// </summary>
        private void InitFlowLayoutPanel1(MyMessageType Type)
        {
            _borderPadding.Bottom = (flowLayoutPanel1.Height - _Col * _BtnHeight) / (_Col - 1);
            _borderPadding.Right = 3;
            _borderPadding.Left = (flowLayoutPanel1.Width - _Row * _BtnWidth - _Row * _borderPadding.Right) / (_Row);

            string[] str = Type == MyMessageType.TRAY ? _stringTray : _stringNozzle;
            for (int i = 0; i < _Row * _Col && i < str.Count(); i++) 
            {
                Button button = new Button();
                button.Height = _BtnHeight;
                button.Width = _BtnWidth;
                button.Margin = _borderPadding;
                button.Text = str[i];
                flowLayoutPanel1.Controls.Add(button);
            }
        }
        /// <summary>
        /// 初始化弹窗按钮显示
        /// </summary>
        private void InitFlowLayoutPanel2(string btnName)
        {
            
            btn_1.Visible = false;
            btn_2.Visible = false;
            btn_3.Visible = false;
            btn_4.Visible = false;
            string[] btnNameList = btnName.Split(',');
            if (btnNameList.Count() > 0)
            {
                btn_1.Text = btnNameList[0];
                btn_1.Visible = true;
            }

            if (btnNameList.Count() > 1)
            {
                btn_2.Text = btnNameList[1];
                btn_2.Visible = true;
            }
            if (btnNameList.Count() > 2)
            {
                btn_3.Text = btnNameList[2];
                btn_3.Visible = true;
            }
            if (btnNameList.Count() > 3)
            {
                btn_4.Text = btnNameList[3];
                btn_4.Visible = true;
            }
        }

        private void InitBtnColor(List<string> pos)
        {
            foreach (string str in pos)
            {
                foreach (var item in flowLayoutPanel1.Controls)
                {
                    if (item is Button)
                    {
                        Button button = (Button)item;
                        if (button.Text == str)
                        {
                            button.BackColor = Color.Red;
                            _NgBtn.Add(button);
                        }
                    }
                }
            }
           
        }

        public void SetCallBack(ReturnResult result)
        {
            _ReturnResult += result;
        }

        private void btn_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            _ReturnResult(button.Text);
           
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (this.Visible == false)
            {
                _timer.Stop();
                return;
            }
            foreach (Button btn in _NgBtn)
            {
                if (btn.BackColor == Color.White)
                {
                    btn.BackColor = Color.Red;
                }
                else
                {
                    btn.BackColor = Color.White;
                }
            }
        }
    }


    public enum MyMessageType
    {
        NONE = -1,
        TRAY,
        NOZZLE
    }
    public enum MyMessageBtnType
    {
        NONE = -1,
        Retry,
        Cancel,
        RetryAndCancel
    }

    public enum MyDialogResult
    {
        NONE= 0,
        Retry,
        Cancel
    }


}
