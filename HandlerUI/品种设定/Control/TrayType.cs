using EW.Hanlder.Common.Commons;
using HandlerData.UIData;
using HandlerLog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI.品种设定.Control
{
    public partial class TrayType : UserControl, NLanguage.ILangChanged
    {
        private event Action<string> _OnCopyTrayType;

        public TrayType()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
            Init();
        }

        private void Init()
        {
            IsShowUsePanelCheckBox(false);
            LoadImageFromResourcePath(pictureBox_imageSize,HandlerUI.Properties.Resources.TrayType_TraySize);
        }

        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.品种设定", this);
        }

        private string GetResxString(string key)
        {
            return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(), "Language.品种设定", GetType().Name, key);
        }

        public void setCopyTrayCallBack(Action<string> copyTrayTypeCallBack)
        {
            _OnCopyTrayType += copyTrayTypeCallBack;
        }

        public void CopyTray(TrayType trayType)
        {
            this.textBox_TrayName1.Text = trayType.textBox_TrayName1.Text;
            this.textBox1.Text = trayType.textBox1.Text;
            this.textBox2.Text = trayType.textBox2.Text;
            this.textBox5.Text = trayType.textBox5.Text;
            this.textBox7.Text = trayType.textBox7.Text;
            this.textBox3.Text = trayType.textBox3.Text;
            this.textBox4.Text = trayType.textBox4.Text;
            this.textBox6.Text = trayType.textBox6.Text;
            this.textBox8.Text = trayType.textBox8.Text;
            this.txt_assimilate.Text = trayType.txt_assimilate.Text;
            this.txt_thickness.Text = trayType.txt_thickness.Text;
        }
        /// <summary>
        /// 根据资源的完整路径在PictureBox中显示图片
        /// </summary>
        /// <param name="resourceFullPath"></param>
        /// <param name="assembly"></param>
        private void LoadImageFromResourcePath(PictureBox pictureBox, Image resourceImage, Assembly assembly = null)
        {
            if (pictureBox.Image != null)
            {
                pictureBox.Image.Dispose();
                pictureBox.Image = null;
            }

            try
            {
                if (resourceImage != null)
                {
                    pictureBox.Image = resourceImage;
                    pictureBox.SizeMode = PictureBoxSizeMode.Zoom; // 按比例缩放
                }
                else
                {
                    MessageBox.Show("资源图片不存在或为空", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"显示图片失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void IsShowUsePanelCheckBox(bool IsShow)
        {
            checkBox_UsePanel1.Visible = IsShow;
            checkBox_UsePanel2.Visible = IsShow;
            comboBox_SelectTypeForCopy.Visible = !IsShow;
            label10.Visible = !IsShow;
            button_Copy.Visible = !IsShow;
        }

        public void CleanTrayInit(bool IsShow)
        {
            checkBox_UsePanel1.Visible = IsShow;
            checkBox_UsePanel2.Visible = IsShow;
            comboBox_SelectTypeForCopy.Visible = IsShow;
            label10.Visible = IsShow;
            button_Copy.Visible = IsShow;
            textBox_TrayName1.Visible = IsShow;
            label1.Visible = IsShow;
            textBox8.Visible = IsShow;
            label9.Visible = IsShow;
            label8.Visible = IsShow;
            textBox7.Visible = IsShow;
        }

        public void InitComboBox_SelectTypeForCopyItems(string[] Types)
        {
            foreach (var item in Types)
            {
                comboBox_SelectTypeForCopy.Items.Add(item);
            }
        }

        private void button_Copy_Click(object sender, EventArgs e)
        {
            try
            {
                string type = comboBox_SelectTypeForCopy.Text;
                _OnCopyTrayType?.Invoke(type);
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"品种设定 点击复制料盘时出现异常", ex);
            }
          
        }
        public void InitData(TrayTypeInfo info)
        {
            try
            {
                if (info == null) info = new TrayTypeInfo();
                textBox_TrayName1.Text = info._TrayTypeName;
                textBox5.Text = info._TrayRow.ToString();
                textBox6.Text = info._TrayCol.ToString();
                textBox1.Text = info._XYStartPos[0].ToString();
                textBox3.Text = info._XYStartPos[1].ToString();

                textBox2.Text = info._XYOffset[0].ToString();
                textBox4.Text = info._XYOffset[1].ToString();

                textBox7.Text = info._XY伸缩[0].ToString();
                textBox8.Text = info._XY伸缩[1].ToString();

                checkBox_UsePanel1.Checked = info._UsePanel[0];
                checkBox_UsePanel2.Checked = info._UsePanel[1];
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"品种设定 料盘类型UI 初始化数据出现异常", ex);
            }


        }

        public TrayTypeInfo getTrayData()
        {
            try
            {
                TrayTypeInfo info = new TrayTypeInfo();

                info._TrayTypeName = textBox_TrayName1.Text;

                if (short.TryParse(textBox5.Text, out short trayRow))
                {
                    info._TrayRow = trayRow;
                }

                if (short.TryParse(textBox6.Text, out short trayCol))
                {
                    info._TrayCol = trayCol;
                }

                if (info._XYStartPos != null && info._XYStartPos.Length >= 2)
                {
                    if (double.TryParse(textBox1.Text, out double startX))
                    {
                        info._XYStartPos[0] = startX;
                    }

                    if (double.TryParse(textBox3.Text, out double startY))
                    {
                        info._XYStartPos[1] = startY;
                    }
                }

                if (info._XYOffset != null && info._XYOffset.Length >= 2)
                {
                    if (double.TryParse(textBox2.Text, out double offsetX))
                    {
                        info._XYOffset[0] = offsetX;
                    }

                    if (double.TryParse(textBox4.Text, out double offsetY))
                    {
                        info._XYOffset[1] = offsetY;
                    }
                }

                if (info._XY伸缩 != null && info._XY伸缩.Length >= 2)
                {
                    if (double.TryParse(textBox7.Text, out double stretchX))
                    {
                        info._XY伸缩[0] = stretchX;
                    }

                    if (double.TryParse(textBox8.Text, out double stretchY))
                    {
                        info._XY伸缩[1] = stretchY;
                    }
                }

                if (info._UsePanel != null && info._UsePanel.Length >= 2)
                {
                    info._UsePanel[0] = checkBox_UsePanel1.Checked;
                    info._UsePanel[1] = checkBox_UsePanel2.Checked;
                }

                return info;
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"品种设定 料盘类型UI 保存数据出现异常", ex);
                return null;
            }

        }

        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBoxKeyPressHelper.Instance.TextBox_Decimal_KeyPress(sender, e);
        }

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBoxKeyPressHelper.Instance.TextBox_NumberKeyPress(sender, e);
        }
    }
}
