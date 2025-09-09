using HandlerData.FileOperation;
using HandlerData.TrayNozzleManager;
using HandlerData.UIData;
using HandlerLog;
using NVarConfig;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HandlerUI.品种设定.Control
{
    public partial class TrayDefinitionView : UserControl, NLanguage.ILangChanged
    {
        private string[] _TrayName = { "TrayLoad", "TrayEmpty", "TrayAuto1", "TrayAuto2", "TrayAuto3", "TrayFix1", "TrayFix2", "TrayFix3" };
        public string[] _TrayType { get; set; } = { "Type1", "Type2", "Type3" };
        public string[] _TakeType { get; set; } = { "Optimal", "Row" , "One" };
        public string[] _RotationType { get; set; } = { "Rot0", "Rot90", "Rotm90", "Rot180" };
        private VarInteface m_reg = VarInteface.GetInstance();
        public TrayDefinitionView()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
            Init();
            languageChanged();
        }

        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.品种设定", this);
            languageChanged();
        }

        private string GetResxString(string key)
        {
            return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(), "Language.品种设定", GetType().Name, key);
        }

        private void languageChanged()
        {
            try
            {
                int index = comboBox_TrayDefMode.SelectedIndex;
                comboBox_TrayDefMode.Items.Clear();
                comboBox_TrayDefMode.Items.Add((_TakeType[0]));
                comboBox_TrayDefMode.Items.Add((_TakeType[1]));
                comboBox_TrayDefMode.Items.Add((_TakeType[2]));
                comboBox_TrayDefMode.SelectedIndex = index;

                ///更新表格里面的取料类型
                //for (int i = 0; i < dataGridView_TrayDef.RowCount; i++)
                //{
                //    dataGridView_TrayDef.Rows[i].Cells[2].Value = GetResxString(dataGridView_TrayDef.Rows[i].Cells[2].Value.ToString());
                //}
                ///更新tabPages页面名称

                foreach (TabPage item in tabControl1.TabPages)
                {
                    item.Text = GetResxString(item.Tag.ToString());
                }

            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error("品种维护 料盘 切换多语言时出现异常", ex);
            }
            ///更新取料类型
           
        }
         
        private void Init()
        {
            try
            {
                trayType_CarType1.InitComboBox_SelectTypeForCopyItems(new string[] { "Type2", "Type3" });
                trayType_CarType2.InitComboBox_SelectTypeForCopyItems(new string[] { "Type1", "Type3" });
                trayType_CarType3.InitComboBox_SelectTypeForCopyItems(new string[] { "Type1", "Type2" });

                trayType_Tem.IsShowUsePanelCheckBox(true);//设置温度面板显示
                comboBox_TrayDefType.Items.Add(_TrayType[0]);
                comboBox_TrayDefType.Items.Add(_TrayType[1]);
                comboBox_TrayDefType.Items.Add(_TrayType[2]);

                trayType_CarType1.setCopyTrayCallBack(OnCopyTray);
                trayType_CarType2.setCopyTrayCallBack(OnCopyTray);
                trayType_CarType3.setCopyTrayCallBack(OnCopyTray);

                comboBox_TrayDefMode.Items.Add(_TakeType[0]);
                comboBox_TrayDefMode.Items.Add(_TakeType[1]);
                comboBox_TrayDefMode.Items.Add(_TakeType[2]);

                comboBox_TrayDefRotateLoad.Items.Add(_RotationType[0]);
                comboBox_TrayDefRotateLoad.Items.Add(_RotationType[1]);
                comboBox_TrayDefRotateLoad.Items.Add(_RotationType[2]);

                comboBox_TrayDefRotateULoad.Items.Add(_RotationType[0]);
                comboBox_TrayDefRotateULoad.Items.Add(_RotationType[1]);
                comboBox_TrayDefRotateULoad.Items.Add(_RotationType[2]);
                InitDataGridViewStyle();
                InitData();
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"品种设定  料盘  初始化参数失败", ex);
            }

        }

        private void OnCopyTray(string type)
        {
            try
            {
                TrayType sourceTray = GetCurrentTabTrayType();
                TrayType targetTray = GetTargetTrayType(type);
                sourceTray.CopyTray(targetTray);
                sourceTray.Refresh();
                this.Refresh();
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"品种设定  料盘  复制料盘参数失败", ex);
            }
          
        }

        private TrayType GetCurrentTabTrayType()
        {
            switch (tabControl1.SelectedIndex)
            {
                case 0: return trayType_CarType1;
                case 1: return trayType_CarType2;
                case 2: return trayType_CarType3;
                default: return null;
            }
        }

        private TrayType GetTargetTrayType(string type)
        {
            switch (type)
            {
                case "Type1": return trayType_CarType1;
                case "Type2": return trayType_CarType2;
                case "Type3": return trayType_CarType3;
                default: return null;
            }
        }

        private void InitDataGridViewStyle()
        {
            try
            {
                dataGridView_TrayDef.RowCount = 9;
                dataGridView_TrayDef.ColumnCount = 3;
                dataGridView_TrayDef.AllowUserToAddRows = false; // 禁止自动添加行
                dataGridView_TrayDef.RowHeadersVisible = false;//隐藏行头
                dataGridView_TrayDef.ColumnHeadersVisible = false; // 隐藏猎头
                dataGridView_TrayDef.DefaultCellStyle.Font = new Font("微软雅黑", 10f, FontStyle.Regular);
                dataGridView_TrayDef.GridColor = Color.White; // 网格线颜色设为与背景色一致
                dataGridView_TrayDef.CellBorderStyle = DataGridViewCellBorderStyle.None; // 取消单元格边框
                foreach (DataGridViewRow row in dataGridView_TrayDef.Rows)
                {
                    row.Height = ((dataGridView_TrayDef.Height/* - dataGridView_TrayDef.ColumnHeadersHeight*/) / dataGridView_TrayDef.RowCount);
                }
                dataGridView_TrayDef.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView_TrayDef.AllowUserToResizeColumns = false;
                dataGridView_TrayDef.AllowUserToResizeRows = false;
                dataGridView_TrayDef.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"品种设定  料盘 料盘定义  数据表格失败", ex);
            }

        }

        private void InitDataGridViewData(TraySetting[] traySetting)
        {
            try
            {
                for (int i = 0; i < dataGridView_TrayDef.RowCount && i < _TrayName.Length; i++)
                {
                    dataGridView_TrayDef.Rows[i].Cells[0].Value = _TrayName[i];
                    dataGridView_TrayDef.Rows[i].Cells[1].Value = _TrayType[traySetting[i]._TrayType];
                    dataGridView_TrayDef.Rows[i].Cells[2].Value = _TakeType[(int)traySetting[i]._TakeType];
                }
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"品种设定  料盘 料盘定义  初始化数据表格数据失败", ex);
            }
        }

        private void dataGridView_TrayDef_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string[] strs = { "", "", "" };
                for (int col = 0; col < dataGridView_TrayDef.ColumnCount; col++) 
                {
                    var selectedValue = dataGridView_TrayDef.Rows[e.RowIndex].Cells[col].Value;
                    strs[col] = selectedValue == null || selectedValue == DBNull.Value ? string.Empty : selectedValue.ToString();
                }
                label_TrayDefName.Text = strs[0];
                comboBox_TrayDefType.Text = strs[1];
                comboBox_TrayDefMode.Text = strs[2];
            }
            catch (Exception ex) 
            {
                HLog.Instance.WriteLogUI_Error($"品种设定  料盘 料盘定义  点击数据表格时出现异常 ", ex);
            }
          
        }

        private void button_TrayDefSet_Click(object sender, EventArgs e)
        {
            try
            {
                string[] strInfo = { "", "", "" };
                strInfo[0] = label_TrayDefName.Text;
                strInfo[1] = comboBox_TrayDefType.Text;
                strInfo[2] = comboBox_TrayDefMode.Text;
                for (short row = 0; row < dataGridView_TrayDef.Rows.Count; row++)
                {
                    var selectedValue = dataGridView_TrayDef.Rows[row].Cells[0].Value;
                    string trayName = selectedValue == null || selectedValue == DBNull.Value ? string.Empty : selectedValue.ToString();
                    if (trayName == strInfo[0])
                    {
                        for (int col = 0; col < strInfo.Length; col++)
                        {
                            dataGridView_TrayDef.Rows[row].Cells[col].Value = strInfo[col];
                        }
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"品种设定  料盘 料盘定义  点击Set按钮设置料盘数据时出现异常 ", ex);
            }

        }

        /// <summary>
        /// 绑定配方改变
        /// </summary>
        /// <param name="action"></param>
        public void RegisterVarietylChanged(Action<Action> subscribe)
        {
            subscribe(InitData);
        }

        private void InitData()
        {
            try
            {
                TrayDefinitionInfo info = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo;
                trayType_CarType1.InitData(info._TrayType[0]);
                trayType_CarType2.InitData(info._TrayType[1]);
                trayType_CarType3.InitData(info._TrayType[2]);
                trayType_Tem.InitData(info._HeatRefrigeraPanel);
                textBox_TrayDef_Car_XSpacing.Text = info._CarInfo._XOffset.ToString();
                textBox_TrayDef_Car_YSpacing.Text = info._CarInfo._YOffset.ToString();

                textBox_TrayDef_CarA_XOffset.Text = info._CarInfo._Car_AB_XY_中心偏移[0, 0].ToString();
                textBox_TrayDef_CarA_YOffset.Text = info._CarInfo._Car_AB_XY_中心偏移[0, 1].ToString();

                textBox_TrayDef_CarB_XOffset.Text = info._CarInfo._Car_AB_XY_中心偏移[1, 0].ToString();
                textBox_TrayDef_CarB_YOffset.Text = info._CarInfo._Car_AB_XY_中心偏移[1, 1].ToString();
                comboBox_TrayDefRotateLoad.Text = _RotationType[(int)info._RotationInfo._LoadRotation];
                comboBox_TrayDefRotateULoad.Text = _RotationType[(int)info._RotationInfo._ULoadRotation];
                InitDataGridViewData(info._TraySetting);
                SaveParameter(info, false);
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"品种设定  料盘   初始化数据异常 ", ex);
            }
           
        }

        private void button_Apply_Click(object sender, EventArgs e)
        {
            try
            {
                TrayDefinitionInfo oldInfo = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo;
                TrayDefinitionInfo info = new TrayDefinitionInfo();
                info._TrayType[0] = trayType_CarType1.getTrayData();
                info._TrayType[1] = trayType_CarType2.getTrayData();
                info._TrayType[2] = trayType_CarType3.getTrayData();
                info._HeatRefrigeraPanel = trayType_Tem.getTrayData();
                if (double.TryParse(textBox_TrayDef_Car_XSpacing.Text, out double XSpacing))
                {
                    info._CarInfo._XOffset = XSpacing;
                }
                if (double.TryParse(textBox_TrayDef_Car_YSpacing.Text, out double YSpacing))
                {
                    info._CarInfo._YOffset = YSpacing;
                }

                if (double.TryParse(textBox_TrayDef_CarA_XOffset.Text, out double carAX))
                {
                    if (info._CarInfo._Car_AB_XY_中心偏移 != null &&
                        info._CarInfo._Car_AB_XY_中心偏移.GetLength(0) > 0 &&
                        info._CarInfo._Car_AB_XY_中心偏移.GetLength(1) > 0)
                    {
                        info._CarInfo._Car_AB_XY_中心偏移[0, 0] = carAX;
                    }
                }

                if (double.TryParse(textBox_TrayDef_CarA_YOffset.Text, out double carAY))
                {
                    if (info._CarInfo._Car_AB_XY_中心偏移 != null &&
                        info._CarInfo._Car_AB_XY_中心偏移.GetLength(0) > 0 &&
                        info._CarInfo._Car_AB_XY_中心偏移.GetLength(1) > 1)
                    {
                        info._CarInfo._Car_AB_XY_中心偏移[0, 1] = carAY;
                    }
                }

                if (double.TryParse(textBox_TrayDef_CarB_XOffset.Text, out double carBX))
                {
                    if (info._CarInfo._Car_AB_XY_中心偏移 != null &&
                        info._CarInfo._Car_AB_XY_中心偏移.GetLength(0) > 1 &&
                        info._CarInfo._Car_AB_XY_中心偏移.GetLength(1) > 0)
                    {
                        info._CarInfo._Car_AB_XY_中心偏移[1, 0] = carBX;
                    }
                }

                if (double.TryParse(textBox_TrayDef_CarB_YOffset.Text, out double carBY))
                {
                    if (info._CarInfo._Car_AB_XY_中心偏移 != null &&
                        info._CarInfo._Car_AB_XY_中心偏移.GetLength(0) > 1 &&
                        info._CarInfo._Car_AB_XY_中心偏移.GetLength(1) > 1)
                    {
                        info._CarInfo._Car_AB_XY_中心偏移[1, 1] = carBY;
                    }
                }
                bool isUpdateTray = false;
                for (int row = 0; row < dataGridView_TrayDef.RowCount; row++)
                {
                    info._TraySetting[row]._TrayName = dataGridView_TrayDef.Rows[row].Cells[0].Value == null || dataGridView_TrayDef.Rows[row].Cells[0].Value == DBNull.Value ? string.Empty : dataGridView_TrayDef.Rows[row].Cells[0].Value.ToString();

                    string typeStr = dataGridView_TrayDef.Rows[row].Cells[1].Value == null || dataGridView_TrayDef.Rows[row].Cells[1].Value == DBNull.Value ? string.Empty : dataGridView_TrayDef.Rows[row].Cells[1].Value.ToString();

                    for (ushort i = 0; i < _TrayType.Length; i++)
                    {
                        if (typeStr == _TrayType[i])
                        {
                            info._TraySetting[row]._TrayType = i;
                            info._TraySetting[row]._TrayTypeInfo = info._TrayType[i];
                            if (!info._TraySetting[row]._TrayTypeInfo.AreEqual(oldInfo._TraySetting[row]._TrayTypeInfo) && isUpdateTray == false)
                            {
                                DialogResult dialogResult = MessageBox.Show($"检测到料盘参数改变,会初始化所有料盘，是否继续保存参数？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                                if (dialogResult == DialogResult.Yes)
                                {
                                    isUpdateTray = true;
                                }
                                else
                                {
                                    InitData();//回滚参数
                                    return;
                                }

                            }
                        }
                    }
                    typeStr = dataGridView_TrayDef.Rows[row].Cells[2].Value == null || dataGridView_TrayDef.Rows[row].Cells[2].Value == DBNull.Value ? string.Empty : dataGridView_TrayDef.Rows[row].Cells[2].Value.ToString();
                    for (short i = 0; i < _TakeType.Length; i++)
                    {
                        if (typeStr == _TakeType[i])
                        {
                            info._TraySetting[row]._TakeType = (TakeMaterialsType)i;
                        }
                    }
                }
                info._RotationInfo._LoadRotation = (RotationType)comboBox_TrayDefRotateLoad.SelectedIndex;
                info._RotationInfo._ULoadRotation = (RotationType)comboBox_TrayDefRotateULoad.SelectedIndex; ;

                HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo = info;
                HandlerInfo.Instance.SaveVarietySettingInfo();
                SaveParameter(info, isUpdateTray);
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"品种设定  料盘   保存数据异常 ", ex);
            }

        }

        private void SaveParameter(TrayDefinitionInfo info,bool isUpdateTray)
        {
            m_reg.SetDValue("上料料盘行数", info._LoadTray._TrayTypeInfo._TrayRow);
            m_reg.SetDValue("上料料盘列数", info._LoadTray._TrayTypeInfo._TrayCol);

            m_reg.SetDValue("温度盘行数", info._HeatRefrigeraPanel._TrayRow);
            m_reg.SetDValue("温度盘列数", info._HeatRefrigeraPanel._TrayCol);

            m_reg.SetDValue("OK下料盘行数", info._Auto1Tray._TrayTypeInfo._TrayRow);
            m_reg.SetDValue("OK下料盘列数", info._Auto1Tray._TrayTypeInfo._TrayCol);

            m_reg.SetDValue("NG1下料盘行数", info._Auto2Tray._TrayTypeInfo._TrayRow);
            m_reg.SetDValue("NG1下料盘列数", info._Auto2Tray._TrayTypeInfo._TrayCol);

            m_reg.SetDValue("NG2下料盘行数", info._Auto3Tray._TrayTypeInfo._TrayRow);
            m_reg.SetDValue("NG2下料盘列数", info._Auto3Tray._TrayTypeInfo._TrayCol);

            m_reg.SetDValue("FIX1下料盘行数", info._Fix1Tray._TrayTypeInfo._TrayRow);
            m_reg.SetDValue("FIX1下料盘列数", info._Fix1Tray._TrayTypeInfo._TrayCol);

            m_reg.SetDValue("FIX2下料盘行数", info._Fix2Tray._TrayTypeInfo._TrayRow);
            m_reg.SetDValue("FIX2下料盘列数", info._Fix2Tray._TrayTypeInfo._TrayCol);

            m_reg.SetDValue("FIX3下料盘行数", info._Fix3Tray._TrayTypeInfo._TrayRow);
            m_reg.SetDValue("FIX3下料盘列数", info._Fix3Tray._TrayTypeInfo._TrayCol);
            if (isUpdateTray)
            {
                TrayManager.GetInstance().InitTray();
            }
        }
    }
}
