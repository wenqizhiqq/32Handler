using EW.Hanlder.Common.Commons;
using NMotionCtrl;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;


namespace HandlerUI.诊断.Control
{
    public partial class Diag_LoadULoadArm : UserControl, NLanguage.ILangChanged
    {
        private Timer _UpdateStatus = new Timer();
        public DiagnosisView_ArmType _ArmType { get; set; }
        public string[] _LoadTrayName { get; set; } = {"预温盘1","预温盘2","小车A","小车B", "上料盘", "清洁盘" };
        public string[] _ULoadTrayName { get; set; } = { "小车A", "小车B", "手动盘1", "自动盘1", "手动盘2", "自动盘2", "手动盘3", "自动盘3", };


        private MotionCtrl _Motion = MotionCtrl.GetInstance();
        /// <summary>
        /// 显示吸嘴IO状态集合
        /// </summary>
        private List<Button> _ReadIOButtonList = new List<Button>();
        

        public Diag_LoadULoadArm()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
            Init();
           
        }
        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.诊断", this);

            LanguageCHanged();
            InitTrayRadioBtn(_ArmType);
        }

        private void LanguageCHanged()
        {
           
        }

        private string GetResxString(string key)
        {
            return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(), "Language.诊断", GetType().Name, key);
        }
        private void Init()
        {
            _UpdateStatus.Interval = 500;
            _UpdateStatus.Tick += new EventHandler(UpdateStatus_Tick);
            GetAllTagButton_ByType(_ReadIOButtonList, this, "IORead");
        }
        private void GetAllTagButton_ByType(List<Button> buttonList, System.Windows.Forms.Control parentControl, string typeStr)
        {
            foreach (System.Windows.Forms.Control control in parentControl.Controls)
            {
                if (control is Button button && button.Tag != null)
                {
                    if (button.Tag.ToString().Contains(typeStr))
                        buttonList.Add(button);
                }
                else if (control.HasChildren)
                {
                    GetAllTagButton_ByType(buttonList, control, typeStr);
                }
            }
        }
        private void UpdateStatus_Tick(object sender, EventArgs e)
        {
            if(Visible == false && _UpdateStatus.Enabled == true) { _UpdateStatus.Stop(); }
            UpdateIOStatusButton();
        }

        private void UpdateIOStatusButton()
        {
            int index = _ArmType == DiagnosisView_ArmType.LoadArm ? 1 : 2; 
            foreach (var button in _ReadIOButtonList)
            {
                string[] strings = button.Tag.ToString().Split('|');
                short value = _Motion.ReadIO(strings[index]);
                button.BackColor = value == 1 ? Color.Green : Color.Red;
            }
        }


        /// <summary>
        /// 初始化 料盘显示
        /// </summary>
        /// <param name="ArmType"></param>
        public void InitTrayRadioBtn(DiagnosisView_ArmType ArmType)
        {
            _ArmType = ArmType;
            string[] trayNames;
            if (ArmType == DiagnosisView_ArmType.LoadArm)
            {
                trayNames = _LoadTrayName;
            }
            else
            {
                trayNames = _ULoadTrayName;
            }
            InitTrayRadioBtn(trayNames);
        }

        private void InitTrayRadioBtn(string[] trayNames)
        {
            ushort count = 0;
            foreach (var ctrl in groupBox_TrayCheck.Controls)
            {
                if (ctrl is RadioButton radioBtn && radioBtn.Tag.ToString() != "Empty") 
                {
                    if (count < trayNames.Length) 
                    {
                        radioBtn.Text = GetResxString(trayNames[count]); // 后续翻译要从资源文件取名字
                        radioBtn.Tag = trayNames[count];//后面获取点击索引用这个，这个不参与翻译，用于按钮的唯一标识
                        radioBtn.Visible = true;
                        count++;
                    }
                    else
                    {
                        radioBtn.Visible = false;//用不完的全部隐藏
                    }
                }
            }
        }

        private void Diag_LoadULoadArm_VisibleChanged(object sender, EventArgs e)
        {
            //切换定时器刷新停止
            if (this.Visible == true && _UpdateStatus.Enabled == false)
                _UpdateStatus.Start();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_Go_Click(object sender, EventArgs e)
        {
            //吸嘴编号
            short nozzleNum = GetNozzleRadioBtnCheckedNum();
            //料盘名
            string trayName = GetTrayRadioBtnCheckedText();
            ///待完善 
        }
        /// <summary>
        /// 吸嘴抬高
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_NozzleRaise_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            string btnTag = button.Tag.ToString();
            if (btnTag == "全高位")
            {
                //全部抬高
            }
            else
            {
                short NozzleNum = Convert.ToInt16(btnTag.Substring(3));
                //抬起编号为 NozzleNum的吸嘴

                //要封装一个函数，给定吸嘴编号抬高，-1代表全部抬高
            }
        }
        /// <summary>
        /// 吸嘴取料
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_NozzleTake_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender; 
            string btnTag = button.Tag.ToString();
            if (btnTag == "全取")
            {
                //全部取料
            }
            else
            {
                short NozzleNum = Convert.ToInt16(btnTag.Substring(3));
               
                //给上面抬高一样
            }
        }
        /// <summary>
        /// 吸嘴放料
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_NozzlePut_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            string btnTag = button.Tag.ToString();
            if (btnTag == "全放")
            {
                //全部取料
            }
            else
            {
                short NozzleNum = Convert.ToInt16(btnTag.Substring(3));

                //给上面抬高一样
            }
        }
        /// <summary>
        /// 获取吸嘴选择的编号
        /// </summary>
        /// <returns></returns>
        private short GetNozzleRadioBtnCheckedNum()
        {
            RadioButton radioButton = GetCheckRadioBtn(groupBox_Nozzle);
            return Convert.ToInt16(radioButton.Text.Substring(1));
        }
        /// <summary>
        /// 获取料盘选择的名称
        /// </summary>
        /// <returns></returns>
        private string GetTrayRadioBtnCheckedText()
        {
            RadioButton radioButton = GetCheckRadioBtn(groupBox_TrayCheck);
            return radioButton.Tag.ToString();
        }
        /// <summary>
        /// 根据容器获取当前选择的 RadioButton
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        private RadioButton GetCheckRadioBtn(System.Windows.Forms.Control control)
        {
            foreach (var ctrl in control.Controls)
            {
                if (ctrl is RadioButton radioBtn && radioBtn.Checked == true)
                {
                    return radioBtn;
                }
            }
            return null;
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBoxKeyPressHelper.Instance.TextBox_NumberKeyPress(sender, e);
        }
    }

    public enum DiagnosisView_ArmType
    {
        /// <summary>
        /// 无
        /// </summary>
        None = -1,
        /// <summary>
        /// 上料臂
        /// </summary>
        LoadArm,
        /// <summary>
        /// 下料臂
        /// </summary>
        ULoadArm
    }
}
