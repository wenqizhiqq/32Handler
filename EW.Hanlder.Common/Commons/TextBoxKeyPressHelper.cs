 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EW.Hanlder.Common.Commons
{
    public class TextBoxKeyPressHelper
    {
        private static readonly Lazy<TextBoxKeyPressHelper> _instance = new Lazy<TextBoxKeyPressHelper>(() => new TextBoxKeyPressHelper());
        public static TextBoxKeyPressHelper Instance => _instance.Value;

        public  void ProcessControlsRecursive(Control parentControl)
        {
            foreach (Control control in parentControl.Controls)
            {
                ProcessControl(control);

                // 递归处理子控件
                if (control.HasChildren)
                {
                    ProcessControlsRecursive(control);
                }
            }
        }
        private void ProcessContainerControl(Control container)
        {
            ProcessControlsRecursive(container);
        }

        private void ProcessControl(Control control)
        {
            try
            {
                switch (control)
                {
                    case TableLayoutPanel tableLayout:
                        ProcessContainerControl(tableLayout);
                        break;
                    //case GroupBox uiGroupBox when uiGroupBox.GetType() == typeof(GroupBox):
                    //    ProcessContainerControl(uiGroupBox);
                        //break;
                    case Panel uiPanel when uiPanel.GetType() == typeof(Panel):
                        ProcessContainerControl(uiPanel);
                        break;
                    case GroupBox groupBox:
                        ProcessContainerControl(groupBox);
                        break;
                    case TextBox uiTextBox when uiTextBox.GetType() == typeof(TextBox):
                        uiTextBox.KeyPress -= UiTextBox_KeyPress;
                        uiTextBox.KeyPress += UiTextBox_KeyPress;
                        break; 
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void UiTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(sender is TextBox textBox) || textBox.Tag == null)
            {
                return;
            }
            string tagVal = Convert.ToString(textBox.Tag);
            switch (tagVal)
            {
                case "_ExcessivePressure":
                case "_Speed":
                case "_AccDec":
                case "_单IC接触力": 
                case "_补偿IC":
                case "_接触力":
                case "_测试座压力_PV":
                case "_测试座压力_SV": 
                    TextBox_Decimal_KeyPress(sender, e);
                    break;
                case "textBox3":
                case "textBox4":
                case "textBox5":
                case "textBox6":
                case "textBox10":
                case "textBox9":
                case "textBox8":
                case "textBox7":
                case "textBox12":
                case "textBox11":
                case "textBox17":
                case "textBox18":
                case "textBox13":
                case "textBox14":
                case "textBox16":
                case "textBox15":
                case "textBox19":
                case "textBox20":
                    TextBox_DecimalKeyPress(sender, e);
                    break; 
                default:
                    TextBox_NumberKeyPress(sender, e);
                    break;
            }

            #region MyRegion
            //            _ICCount_LowYield_YieldRate
            //_ICCount_LowYield_YieldRate_ReCheck
            //_Threshold_LowYield_YieldRate
            //_Threshold_LowYield_YieldRate_ReCheck
            //_ICCount_HighYield_YieldRate
            //_ICCount_HighYield_YieldRate_ReCheck
            //_Threshold_HighYield_YieldRate
            //_Threshold_HighYield_YieldRate_ReCheck
            //_F1Threshold_DefProRate
            //_F1Threshold_DefProRate_ReCheck
            //_F2Threshold_DefProRate
            //_F2Threshold_DefProRate_ReCheck
            //_F3Threshold_DefProRate
            //_F3Threshold_DefProRate_ReCheck 
            #endregion
        }

        /// <summary>
        /// 数字输入验证（只允许数字、退格、删除）
        /// </summary>
        public   void TextBox_NumberKeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// 小数输入验证（允许数字、小数点、退格、删除）
        /// </summary>
        public   void TextBox_DecimalKeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox textBox = sender as TextBox;

            // 允许控制字符（退格、删除等）
            if (char.IsControl(e.KeyChar))
                return;

            // 允许数字
            if (char.IsDigit(e.KeyChar))
                return;

            // 允许小数点（只能有一个小数点）
            if (e.KeyChar == '.' || e.KeyChar == ',')
            {
                if (textBox != null && (textBox.Text.Contains('.') || textBox.Text.Contains(',')))
                {
                    e.Handled = true;
                }
                return;
            }

            // 允许负号（只能在开头）
            if (e.KeyChar == '-')
            {
                if (textBox != null && textBox.SelectionStart != 0)
                {
                    e.Handled = true;
                }
                return;
            }

            e.Handled = true;
        }

        /// <summary>
        /// 十六进制输入验证
        /// </summary>
        public   void TextBox_HexKeyPress(object sender, KeyPressEventArgs e)
        {
            // 允许控制字符
            if (char.IsControl(e.KeyChar))
                return;

            // 允许数字 0-9
            if (char.IsDigit(e.KeyChar))
                return;

            // 允许字母 A-F (不区分大小写)
            if ((e.KeyChar >= 'A' && e.KeyChar <= 'F') || (e.KeyChar >= 'a' && e.KeyChar <= 'f'))
                return;

            e.Handled = true;
        }

        /// <summary>
        /// 字母数字输入验证
        /// </summary>
        public   void TextBox_AlphaNumericKeyPress(object sender, KeyPressEventArgs e)
        {
            // 允许控制字符
            if (char.IsControl(e.KeyChar))
                return;

            // 允许字母和数字
            if (char.IsLetterOrDigit(e.KeyChar))
                return;

            e.Handled = true;
        }

        /// <summary>
        /// 字母输入验证
        /// </summary>
        public   void TextBox_AlphabeticKeyPress(object sender, KeyPressEventArgs e)
        {
            // 允许控制字符
            if (char.IsControl(e.KeyChar))
                return;

            // 只允许字母
            if (char.IsLetter(e.KeyChar))
                return;

            e.Handled = true;
        }

        /// <summary>
        /// 正则表达式验证
        /// </summary>
        public   void TextBox_RegexKeyPress(object sender, KeyPressEventArgs e, string regexPattern)
        {
            try
            {
                TextBox textBox = sender as TextBox;
                if (textBox == null) return;

                // 允许控制字符
                if (char.IsControl(e.KeyChar))
                    return;

                // 模拟输入后的文本
                string newText = textBox.Text.Insert(textBox.SelectionStart, e.KeyChar.ToString());

                // 使用正则表达式验证
                if (!Regex.IsMatch(newText, regexPattern))
                {
                    e.Handled = true;
                }
            }
            catch (Exception ex)
            {

                e.Handled = true;
            }
        }

        /// <summary>
        /// 允许输入小数点、数字 =》不允许输入负数
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public  void TextBox_Decimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox textBox = sender as TextBox;

            // 允许退格键
            if (e.KeyChar == (char)8)
            {
                e.Handled = false;
                return;
            }

             
            // 允许小数点
            if (e.KeyChar == '.' || e.KeyChar == ',')
            {
                e.KeyChar = '.';

                if (textBox.Text.Contains(".") ||
                    textBox.Text == "-" ||
                    string.IsNullOrEmpty(textBox.Text))
                {
                    e.Handled = true;
                }
                else
                {
                    e.Handled = false;
                }
                return;
            }

            // 允许数字
            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = false;
                return;
            }

            // 阻止所有其他字符
            e.Handled = true;
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            // 允许删除键和其他功能键
            if (e.KeyCode == Keys.Delete ||
                e.KeyCode == Keys.Left || e.KeyCode == Keys.Right ||
                e.KeyCode == Keys.Home || e.KeyCode == Keys.End ||
                e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
            {
                e.Handled = false;
                return;
            }

            // 允许Ctrl组合键
            if (e.Control &&
                (e.KeyCode == Keys.A || e.KeyCode == Keys.C ||
                 e.KeyCode == Keys.V || e.KeyCode == Keys.X))
            {
                e.Handled = false;
                return;
            }
        }

        
    }
}
