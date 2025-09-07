  using HandlerDB;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HandlerUI.状态显示.Control
{
    public class MaterialsBtn : Button
    {
        /// <summary>
        /// 行号
        /// </summary>
        public int _Row { get; private set; }
        /// <summary>
        /// 列号
        /// </summary>
        public int _Col { get; private set; }
        /// <summary>
        ///  鼠标悬浮显示信息
        /// </summary>
        private ToolTip _toolTip;

        public MaterialCarryInfo _Info { get;  set; } = null;
        public MaterialsBtn(int row, int col)
        {
            _Row = row;
            _Col = col;
            Init();
        }

        private void Init()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.MouseOverBackColor = Color.BlueViolet;
            _toolTip = new ToolTip();
            _toolTip.AutoPopDelay = 32767;
            _toolTip.InitialDelay = 50;    
            //_toolTip.ReshowDelay = 100;
            this.MouseHover += MaterialsBtn_MouseHover;
        }

        /// <summary>
        /// 鼠标悬浮显示内容
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MaterialsBtn_MouseHover(object sender, EventArgs e)
        {
            string tipText = ShowText();
            _toolTip.SetToolTip(this, tipText);
        }
        /// <summary>
        /// 设置显示文本
        /// </summary>
        /// <returns></returns>
        private string ShowText()
        {
            string tipText = $"位置: 第 {_Row} 行, 第 {_Col} 列";
            if (_Info == null)
            {
                return tipText;
            }
            if (_Info._Sn != string.Empty)
            {
                tipText += $"\nSn: {_Info._Sn}";
            }
            if (_Info._TempTrayName != string.Empty)
            {
                tipText += $"\n加热盘名称: {_Info._TempTrayName}";
            }


            if (_Info._StartTime_Temp != DateTime.MinValue && _Info._EndTime_Temp != DateTime.MinValue)
            {
                double testTime = (_Info._EndTime_Temp - _Info._StartTime_Temp).TotalSeconds;
                tipText += $"\n加热盘加热时间: {testTime} 秒";
            }
            else if(_Info._StartTime_Temp != DateTime.MinValue && _Info._EndTime_Temp == DateTime.MinValue)
            {
                double testTime = (DateTime.Now - _Info._StartTime_Temp).TotalSeconds;
                tipText += $"\n加热盘加热时间: {testTime} 秒";
            }
            else
            {
                tipText += $"\n加热盘加热时间: {0} 秒";
            }


            if (_Info._TestResult != string.Empty)
            {
                tipText += $"\n测试结果: {_Info._TestResult}";
            }
            if (_Info._TestChannel != string.Empty)
            {
                tipText += $"\n测试通道: {_Info._TestChannel}";
            }
           
            if (_Info._StartTime_Test != DateTime.MinValue && _Info._EndTime_Test != DateTime.MinValue)
            {
                double testTime = (_Info._EndTime_Test - _Info._StartTime_Test).TotalSeconds;
                tipText += $"\n测试时间: {testTime} 秒";
            }
            else if (_Info._StartTime_Test != DateTime.MinValue && _Info._EndTime_Test == DateTime.MinValue)
            {
                double testTime = (DateTime.Now - _Info._StartTime_Test).TotalSeconds;
                tipText += $"\n测试时间: {testTime} 秒";
            }
            else
            {
                tipText += $"\n测试时间: {0} 秒";
            }
            return tipText;
        }

        public void setStyle()
        {
            base.SetStyle(ControlStyles.Selectable, false);
        }
        public void ResetMaterialCarryInfo(bool isHaveInfo)
        {
            if (isHaveInfo)
            {
                _Info = new MaterialCarryInfo();
            }
            else
            {
                _Info = null;
            }
            
        }
    }
}
