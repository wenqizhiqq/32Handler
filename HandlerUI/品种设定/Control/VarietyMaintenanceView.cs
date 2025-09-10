using EW.Hanlder.Common.Configs;
using HandlerData.FileOperation;
using HandlerData.UIData;
using HandlerLog;
using NVarConfig;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace HandlerUI.品种设定.Control
{
    public partial class VarietyMaintenanceView : UserControl, NLanguage.ILangChanged
    {
        public event Action<List<string>> VarietyNameChanged;
        //public string _VarietyPath { get; set; }//= AppDomain.CurrentDomain.BaseDirectory + "UIInfo\\Variety\\";// "C:\\Users\\Administrator\\Desktop\\新建文件夹\\";
        public string _CurSelVarietyName { get; set; } = "";

        public List<string> _VarietyNameList;
        public List<string> VarietyNameList
        {
            get => _VarietyNameList;
            private set
            {
                if ( _VarietyNameList != value && value != null)
                {
                    _VarietyNameList = value;
                    OnVarietyNameChanged(value);
                }
            }

        }

        public VarietyMaintenanceView()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
            //_VarietyPath = ConfigsManager._VarietySettingInfoPath;
            // 确保目录存在（不存在则创建）
            if (!Directory.Exists(ConfigsManager._VarietySettingInfoPath))
            {
                Directory.CreateDirectory(ConfigsManager._VarietySettingInfoPath);
            }

            UpdateAllVarietyName();
        }

        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.品种设定", this);
        }

        private void OnVarietyNameChanged(List<string> NameList)
        {
            VarietyNameChanged?.Invoke(VarietyNameList);
        }

        /// <summary>
        /// 更新所有配方名字
        /// </summary>
        public void UpdateAllVarietyName()
        {
            listBox_VarietyNameList.Items.Clear();
            VarietyNameList = Common.GetAllFileNamesByPath(ConfigsManager._VarietySettingInfoPath);
            if (VarietyNameList != null)
            {
                foreach (string VarietyName in VarietyNameList)
                {
                    listBox_VarietyNameList.Items.Add(VarietyName);
                }
            }
            listBox_VarietyNameList.Text = VarietySettingInfo._CurVarietySettingInfoName.Split('.')[0];
            this.Refresh();
        }

        /// <summary>
        /// 删除配方
        /// </summary>
        private void DeleteVariety()
        {
            if ("" == _CurSelVarietyName)
            {
                MessageBox.Show("请选择配方");
                return;
            }
            if (VarietyNameIsExit(_CurSelVarietyName))
            {
                string fileName = Path.ChangeExtension(_CurSelVarietyName, Path.GetExtension(ConfigsManager._FileType));
                string fullPath = Path.Combine(ConfigsManager._VarietySettingInfoPath, fileName);
                Common.DeleteFileByPath(fullPath);
            }
            //Common.DeleteFileByPath(Path.Combine(ConfigsManager._VarietySettingInfoPath, _CurSelVarietyName, ConfigsManager._FileType));
        }

        /// <summary>
        /// 新建配方
        /// </summary>
        private void CreateNewVariety()
        {
            string NewVarietyName = textBox_VarietyName.Text;
            if ("" == NewVarietyName)
            {
                MessageBox.Show("请输入新配方名");
                return;
            }
            if (!VarietyNameIsExit(NewVarietyName))
            {
                string fileName = Path.ChangeExtension(NewVarietyName, Path.GetExtension(ConfigsManager._FileType));
                string fullPath = Path.Combine(ConfigsManager._VarietySettingInfoPath, fileName);

                Common.CreateEmptyFile(fullPath);
            }
            else
            {
                MessageBox.Show($"配方中已存在名为【{NewVarietyName}】 的配方");
            }
        }

        /// <summary>
        /// 复制一个新的配方
        /// </summary>
        private void CopyNewVariety()
        {
            string NewVarietyName = textBox_VarietyName.Text;
            if ("" == NewVarietyName)
            {
                MessageBox.Show("请输入新配方名");
                return;

            }
            if (!VarietyNameIsExit(NewVarietyName))
            {
                string fileName = Path.ChangeExtension(_CurSelVarietyName, Path.GetExtension(ConfigsManager._FileType));
                string fullPath = Path.Combine(ConfigsManager._VarietySettingInfoPath, fileName);

                string fileName1 = Path.ChangeExtension(NewVarietyName, Path.GetExtension(ConfigsManager._FileType));
                string fullPath1 = Path.Combine(ConfigsManager._VarietySettingInfoPath, fileName);
                //Common.DeleteFileByPath(fullPath);
                Common.CopyFile(fullPath, fullPath1, true);
            }
            //Common.CopyFile(Path.Combine(ConfigsManager._VarietySettingInfoPath, _CurSelVarietyName, ConfigsManager._FileType), Path.Combine(ConfigsManager._VarietySettingInfoPath, NewVarietyName, ConfigsManager._FileType), true);
            else
            {
                MessageBox.Show($"配方中已存在名为【{NewVarietyName}】 的配方");
            }
        }

        /// <summary>
        /// 重新命名一个配方
        /// </summary>
        private void RenameVariety()
        {
            string NewVarietyName = textBox_VarietyName.Text;
            if ("" == NewVarietyName)
            {
                MessageBox.Show("请输入新配方名");
                return;
            }
            if (!VarietyNameIsExit(NewVarietyName))
            {
                string fileName = Path.ChangeExtension(_CurSelVarietyName, Path.GetExtension(ConfigsManager._FileType));
                string fullPath = Path.Combine(ConfigsManager._VarietySettingInfoPath, fileName);

                string fileName1 = Path.ChangeExtension(NewVarietyName, Path.GetExtension(ConfigsManager._FileType));
                string fullPath1 = Path.Combine(ConfigsManager._VarietySettingInfoPath, fileName);
                Common.RenameFile(fullPath, fullPath1);
            }
            //Common.RenameFile(Path.Combine(ConfigsManager._VarietySettingInfoPath, _CurSelVarietyName, ConfigsManager._FileType), Path.Combine(ConfigsManager._VarietySettingInfoPath, NewVarietyName, ConfigsManager._FileType));
            else
            {
                MessageBox.Show($"配方中已存在名为【{NewVarietyName}】 的配方");
            }
        }

        private void listBox_VarietyNameList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox_VarietyNameList.SelectedIndex != -1)
            {
                _CurSelVarietyName = listBox_VarietyNameList.SelectedItem.ToString();
                textBox_VarietyName.Text = _CurSelVarietyName;
            }
        }

        /// <summary>
        /// 判断配方名字是否存在，true 存在
        /// </summary>
        /// <returns></returns>
        private bool VarietyNameIsExit(string name)
        {
            if ("" == name) return false;
            VarietyNameList = Common.GetAllFileNamesByPath(ConfigsManager._VarietySettingInfoPath);
            if (VarietyNameList != null)
            {
                foreach (string Name in VarietyNameList)
                {
                    if (name == Name)
                    {
                        return true; //存在配方
                    }
                }
            }
            return false;
        }

        private void button_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            switch (button.Tag)
            {
                case "新建": { CreateNewVariety(); } break;
                case "删除": { DeleteVariety(); } break;
                case "复制": { CopyNewVariety(); } break;
                case "重命名": { RenameVariety(); } break;
            }
            UpdateAllVarietyName();
            HLog.Instance.WriteLogUI($"用户:[{VarInteface.GetInstance().GetCValue("登录用户名称")}] 点击了  品种设定 品种维护 的{button.Tag}");
        }
    }

}
