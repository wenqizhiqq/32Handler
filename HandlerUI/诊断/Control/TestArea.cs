using NMotionCtrl;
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
   
    public partial class TestArea : UserControl, NLanguage.ILangChanged
    {
        private Timer _UpdateTimer = new Timer();

        private MotionCtrl _MotionCtrl = MotionCtrl.GetInstance();
        /// <summary>                     0               1                   2                               3
        /// 所有显示位置的Button Tag 定义规范： BUtton 的名字 | stationId |  相对于当前工站轴编号(用于显示位置) | PointName (用于走点)|
        /// </summary>
        private List<Button> _PosButtonList = new List<Button>();

        private List<Button> _IOButtonList = new List<Button>();

        public TestArea()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
            GetAllTagButton_ByType(_PosButtonList,this,"|");
            GetAllTagButton_ByType(_IOButtonList, this,"IO");
        }
        private void TestArea_Load(object sender, EventArgs e)
        {
            _UpdateTimer.Interval = 500;
            _UpdateTimer.Tick += new System.EventHandler(OnUpdate_Tick);
        }
        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.诊断", this);

            LanguageCHanged();
        }

        private void LanguageCHanged()
        {
           
        }

        private string GetResxString(string key)
        {
            return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(), "Language.诊断", GetType().Name, key);
        }
        private void OnUpdate_Tick(object sender, EventArgs e)
        {
            if(Visible == false && _UpdateTimer.Enabled == true)
                _UpdateTimer.Stop();

            UpdateButtonPos();
            UpdateIOStatusButton();
        }

        private void UpdateButtonPos()
        {
            NPoint point = new NPoint();
            short sationId, AxisId;
            string btnName;
            foreach (var btn in _PosButtonList)
            {
                string[] tagStr = btn.Tag.ToString().Split('|');
                btnName = tagStr[0];
                sationId = Convert.ToInt16(tagStr[1]);
                AxisId = Convert.ToInt16(tagStr[2]);
                _MotionCtrl.GetPoint(sationId, ref point);
                btn.Text = GetResxString(btnName) + "\n" + point.pos[AxisId].ToString();
            }
        }
        private void UpdateIOStatusButton()
        {
            foreach (var btn in _IOButtonList)
            {
                string[] tagStr = btn.Tag.ToString().Split(',');
                short value = _MotionCtrl.ReadIO(tagStr[1]);
                btn.BackColor = value == 1 ? Color.Red : Color.Green;
            }
        }
        private void GetAllTagButton_ByType(List<Button> buttonList, System.Windows.Forms.Control parentControl,string typeStr)
        {
            foreach (System.Windows.Forms.Control control in parentControl.Controls)
            {
                if (control is Button button && button.Tag != null)
                {
                    if (button.Tag.ToString().Contains(typeStr))
                        buttonList.Add(button);
                }
                else if(control.HasChildren)
                {
                    GetAllTagButton_ByType(buttonList,control, typeStr);
                }
            }
        }

        public void OnPosButtonChecked(Button button)
        {
        }

        private void TestArea_VisibleChanged(object sender, EventArgs e)
        {
            if (_UpdateTimer.Enabled == false && Visible == true) { _UpdateTimer.Start(); }
        }
    }
}
