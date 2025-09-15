using EW.Hanlder.Common.Commons;
using HandlerData.FileOperation;
using HandlerData.TrayNozzleManager;
using HandlerData.UIData;
using HandlerLog;
using NVarConfig;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
namespace HandlerUI.品种设定.Control
{
    public partial class TestModeView : UserControl, NLanguage.ILangChanged
    {
        /// <summary>
        /// 测试通道改变事件
        /// </summary>
        private event Action TestChannelChanged;
        /// <summary>
        /// 所有图片路径
        /// </summary>
        private List<Image> _ImagePaths = new List<Image>();
        /// <summary>
        /// 当前显示的图片索引
        /// </summary>
        private int _CurrentImageIndex = 0;
        /// <summary>
        /// 通道数据
        /// </summary>
        private string[] _SiteData;
        /// <summary>
        /// 检测模组行数
        /// </summary>
        private short _TestRow;
        /// <summary>
        /// 检测模组列数
        /// </summary>
        private short _TestCol;

        public TestModeView()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
              InitData();
        }

        private void TestModeView_Load(object sender, EventArgs e)
        {


        }
        /// <summary>
        /// 绑定通道映射改变
        /// </summary>
        /// <param name="action"></param>
        public void RegisterTestChannelChanged(Action action)
        {
            TestChannelChanged += action;
        }
        /// <summary>
        /// 绑定配方改变
        /// </summary>
        /// <param name="action"></param>
        public void RegisterVarietylChanged(Action<Action> subscribe)
        {
            subscribe(InitData);
        }
        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.品种设定", this);
        }
        private void InitData()
        {
            try
            {
                TestModeInfo _testModeInfo = HandlerInfo.Instance._VarietySettingInfo._TestMode;
                if (_testModeInfo==null)
                {
                    return;
                }
                _TestRow = _testModeInfo._TestRow;
                _TestCol = _testModeInfo._TestCol;
                textBox_Yoffset.Text = _testModeInfo._ColOffset.ToString();
                textBox_Xoffset.Text = _testModeInfo._RowOffset.ToString();

                switch (_testModeInfo._UseCarType)
                {
                    case TestModeInfo_UseCarType.Unknown:
                        break;
                    case TestModeInfo_UseCarType.USETWO:
                        radioButton_UseTwoCar.Checked = true;
                        break;
                    case TestModeInfo_UseCarType.USEFront:
                        radioButton_OnlyUseA.Checked = true;
                        break;
                    case TestModeInfo_UseCarType.USEBack:
                        radioButton_OnlyUseB.Checked = true;
                        break;
                    default:
                        break;
                }
                checkBox_S1.Checked = _testModeInfo._测试位检查[0];
                checkBox_S2.Checked = _testModeInfo._测试位检查[1];
                checkBox_S3.Checked = _testModeInfo._测试位检查[2];
                checkBox_S4.Checked = _testModeInfo._测试位检查[3];
                textBox_time.Text = _testModeInfo._测试位检查_time.ToString();
                textBox_CylinderNum.Text = _testModeInfo._测试位检查_SensorNum.ToString();

                checkBox1.Checked = _testModeInfo._浮动检查传感器[0];
                checkBox2.Checked = _testModeInfo._浮动检查传感器[1];
                checkBox3.Checked = _testModeInfo._浮动检查传感器[2];
                checkBox4.Checked = _testModeInfo._浮动检查传感器[3];
                checkBox5.Checked = _testModeInfo._浮动检查传感器[4];
                checkBox6.Checked = _testModeInfo._浮动检查传感器[5];
                checkBox7.Checked = _testModeInfo._浮动检查传感器[6];
                checkBox8.Checked = _testModeInfo._浮动检查传感器[7];
                _SiteData = _testModeInfo._SiteData;
                _CurrentImageIndex = _testModeInfo._PicSleIndex;
                InitCarType();
                InitDataGridView(dataGridView);
                InitDataGridViewStyle(dataGridView);
                InitDataGridViewData();
                SaveParameter(_testModeInfo);
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"品种设定  测试模式  初始化参数失败", ex);
            }
        }

        #region 初始化小车类型选择
        /// <summary>
        /// 初始化选择小车类型
        /// </summary>
        private void InitCarType()
        {
            //panel_Image.MouseWheel += Panel_Image_MouseWheel;
            mainPictureBox.Text = "没有图片可显示";
            LoadImages();

            if (_ImagePaths.Count > 0)
            {
                ShowImage(_CurrentImageIndex);
            }
        }
        /// <summary>
        /// 加载指定文件夹中的所有图片
        /// </summary>
        private void LoadImages()
        {
            _ImagePaths.Clear();
            Image img1X2 = HandlerUI.Properties.Resources._2X4;
            img1X2.Tag = "1X2";
            _ImagePaths.Add(img1X2);
            Image img2X4 = HandlerUI.Properties.Resources._2X4;
            img2X4.Tag = "2X4";
            _ImagePaths.Add(img2X4);

            Image img2X6 = HandlerUI.Properties.Resources._2X6;
            img2X6.Tag = "2X6";
            _ImagePaths.Add(img2X6);

            Image img2X8 = HandlerUI.Properties.Resources._2X8;
            img2X8.Tag = "2X8";
            _ImagePaths.Add(img2X8);
        }

        /// <summary>
        /// 显示指定索引的图片
        /// </summary>
        /// <param name="index"></param>
        private void ShowImage(int index)
        {

            if (index < 0 || index >= _ImagePaths.Count)
                return;
            try
            {
                mainPictureBox.Image = _ImagePaths[index];
                label_CurCheckCarType.Text = _ImagePaths[index].Tag.ToString();
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"品种设定  测试模式  显示测试类型图片失败", ex);
            }
        }

        /// <summary>
        /// 鼠标滚轮事件处理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Panel_Image_MouseWheel(object sender, MouseEventArgs e)
        {
            if (_ImagePaths.Count == 0)
                return;
            if (e.Delta > 0)
            {
                _CurrentImageIndex = (_CurrentImageIndex + 1) % _ImagePaths.Count;
            }
            else
            {
                _CurrentImageIndex = (_CurrentImageIndex - 1 + _ImagePaths.Count) % _ImagePaths.Count;
            }
            ShowImage(_CurrentImageIndex);
        }
        #endregion

        #region 初始化通道映射表格
        private void InitDataGridViewData()
        {
            try
            {
                dataGridView.CellValueChanged -= dataGridView_CellValueChanged;

                int num = 0;
                int rowCount = dataGridView.RowCount;
                int colCount = dataGridView.ColumnCount - 1; // 排除标题列
                int totalCells = rowCount * colCount;

                for (int rowIndex = 0; rowIndex < rowCount; rowIndex++)
                {
                    if (dataGridView.Rows[rowIndex].IsNewRow)
                        continue;
                    for (int colIndex = 1; colIndex < dataGridView.ColumnCount; colIndex++)
                    {
                        string cellValue = "---"; // 默认值
                        if (num < _SiteData?.Length)
                        {
                            cellValue = _SiteData[num] != "---" ? $"Site{_SiteData[num]}" : "---";
                        }

                        var comboColumn = dataGridView.Columns[colIndex] as DataGridViewComboBoxColumn;
                        if (comboColumn != null && !comboColumn.Items.Contains(cellValue))
                        {
                            cellValue = "---"; // 无效值替换为默认值
                        }
                        dataGridView.Rows[rowIndex].Cells[colIndex].Value = cellValue;
                        num++;
                    }
                }
                dataGridView.CellValueChanged += dataGridView_CellValueChanged;
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"品种设定  测试模式  初始化通道映射表格数据失败", ex);
            }

        }
        private void InitDataGridView(DataGridView dataGridView)
        {
            try
            {
                dataGridView.CellValueChanged -= dataGridView_CellValueChanged; // 先移除事件
                dataGridView.Rows.Clear();
                dataGridView.Columns.Clear();
                dataGridView.DataSource = null;
                dataGridView.AllowUserToAddRows = false;
                dataGridView.ScrollBars = ScrollBars.None;

                dataGridView.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "",
                    Name = "RowTitle",
                    ReadOnly = true,
                    Width = 100
                });
                int maxSite = _TestRow * 2 * _TestCol;
                char colH = 'a';
                for (int col = 0; col < _TestCol; col++, colH++)
                {
                    DataGridViewComboBoxColumn comboColumn = new DataGridViewComboBoxColumn
                    {
                        HeaderText = colH.ToString(),
                        Width = 80,
                        FlatStyle = FlatStyle.Flat,
                        MaxDropDownItems=22
                    };
                    comboColumn.Items.Add("---");
                    for (int i = 1; i <= maxSite; i++)
                    {
                        comboColumn.Items.Add($"Site{i}");
                    }
                    dataGridView.Columns.Add(comboColumn);
                }

                string[] rowTitles = { "ArmA - A", "ArmA - B", "ArmB - A", "ArmB - B" };
                foreach (string title in rowTitles)
                {
                    if (_TestRow == 1 && (title == rowTitles[1] || title == rowTitles[3]))
                    {
                        continue;
                    }
                    int rowIndex = dataGridView.Rows.Add();
                    dataGridView.Rows[rowIndex].Cells["RowTitle"].Value = title;
                    for (int col = 1; col < dataGridView.ColumnCount; col++)
                    {
                        dataGridView.Rows[rowIndex].Cells[col].Value = "---";
                    }
                }
                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    row.Height = (dataGridView.Height - dataGridView.ColumnHeadersHeight) / dataGridView.RowCount;
                }
                dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView.AllowUserToResizeColumns = false;
                dataGridView.AllowUserToResizeRows = false;
                dataGridView.RowHeadersVisible = false;
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"品种设定  测试模式  初始化通道映射表格失败", ex);
            }
        }

        /// <summary>
        /// 初始化DataGridView样式
        /// </summary>
        /// <param name="dgv"></param>
        private void InitDataGridViewStyle(DataGridView dgv)
        {
            try
            {
                dgv.AllowUserToAddRows = false;
                dgv.AllowUserToDeleteRows = false;
                dgv.RowHeadersVisible = false;
                dgv.SelectionMode = DataGridViewSelectionMode.CellSelect;
                dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgv.EnableHeadersVisualStyles = false;
                dgv.GridColor = Color.White;

                dgv.BackgroundColor = Color.White;

                dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = System.Drawing.SystemColors.ScrollBar,
                    ForeColor = Color.Black,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Padding = new Padding(5)
                };

                dgv.DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = System.Drawing.SystemColors.Menu,
                    ForeColor = Color.Black,
                    Font = new Font("Segoe UI", 9),
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Padding = new Padding(3)
                };

                dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(105, 105, 105);
                dgv.DefaultCellStyle.SelectionForeColor = Color.White;

                if (dgv.Columns.Count > 0 && dgv.Columns[0].Name == "RowTitle")
                {
                    dgv.Columns[0].DefaultCellStyle = new DataGridViewCellStyle
                    {
                        BackColor = System.Drawing.SystemColors.ScrollBar,
                        ForeColor = Color.Black,
                        Font = new Font("Segoe UI", 9, FontStyle.Bold),
                        Alignment = DataGridViewContentAlignment.MiddleCenter
                    };
                }

                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    if (col is DataGridViewComboBoxColumn comboCol)
                    {
                        comboCol.FlatStyle = FlatStyle.Flat;
                        comboCol.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
                        comboCol.DefaultCellStyle.BackColor = Color.LightGray;
                        comboCol.DefaultCellStyle.ForeColor = Color.Black;
                    }
                }

                dgv.EditingControlShowing += (sender, e) =>
                {
                    if (e.Control is ComboBox comboBox)
                    {
                        comboBox.BackColor = Color.LightGray;
                        comboBox.ForeColor = Color.Black;
                        comboBox.FlatStyle = FlatStyle.Flat;

                        // 下拉项样式
                        comboBox.DrawMode = DrawMode.OwnerDrawFixed;
                        comboBox.DrawItem -= ComboBox_DrawItem;
                        comboBox.DrawItem += ComboBox_DrawItem;
                    }
                };
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"品种设定  测试模式  初始化通道映射表格样式失败", ex);
            }

        }

        /// <summary>
        /// 自定义下拉项绘制
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ComboBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            try
            {
                if (e.Index < 0) return;
                e.DrawBackground();
                Brush textBrush = e.State.HasFlag(DrawItemState.Selected)
                    ? Brushes.White
                    : Brushes.Black;

                e.Graphics.DrawString(
                    ((ComboBox)sender).Items[e.Index].ToString(),
                    e.Font,
                    textBrush,
                    e.Bounds,
                    StringFormat.GenericDefault
                );
                e.DrawFocusRectangle();
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"品种设定  测试模式  通道映射表格 自定义下拉项绘制 失败", ex);
            }

        }
        /// <summary>
        /// dataGridView 选择值改变事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dataGridView_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && e.ColumnIndex > 0) // 排除行标题列
                {
                    ///这里要把旧的值记录下来
                    //两种方式：1.根据行列 取 _SiteData的值 要把行列转化为编号 
                    //          2.事件
                    var row = e.RowIndex;
                    var column = e.ColumnIndex;
                    var selectedValue = dataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                    string selectedStr = selectedValue == null || selectedValue == DBNull.Value ? string.Empty : selectedValue.ToString();
                    for (int rowIndex = 0; rowIndex < dataGridView.RowCount; rowIndex++)
                    {
                        if (dataGridView.Rows[rowIndex].IsNewRow)
                            continue;
                        for (int colIndex = 1; colIndex < dataGridView.ColumnCount; colIndex++)
                        {
                            var targetValue = dataGridView.Rows[rowIndex].Cells[colIndex].Value;
                            var targetStr = targetValue == null || targetValue == DBNull.Value ? string.Empty : targetValue.ToString();
                            if (targetStr == selectedStr && selectedStr != "---" && (rowIndex != row || colIndex != column))
                            {
                                //做互斥 可以直接把这个单元格的值复制为 - ,也可以自动切换为改变单元格之前的值
                                dataGridView.Rows[rowIndex].Cells[colIndex].Value = _OldValue;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"品种设定  测试模式  通道映射表格 dataGridView 选择值改变事件 失败", ex);
            }

        }
        private string _OldValue = "";
        /// <summary>
        /// 编辑前触发，用于互斥记录旧值
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dataGridView_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            _OldValue = dataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Value == null || dataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Value == DBNull.Value ? string.Empty : dataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString(); ;
        }
        /// <summary>
        /// 获取通道映射表格数据
        /// </summary>
        /// <returns></returns>
        private string[] GetDataGridViewData()
        {
            try
            {
                string[] data = new string[(dataGridView.RowCount) * (dataGridView.ColumnCount - 1)];
                short count = 0;
                for (int row = 0; row < dataGridView.RowCount; row++)
                {
                    for (int col = 1; col < dataGridView.ColumnCount; col++)
                    {
                        data[count] = dataGridView.Rows[row].Cells[col].Value == null || dataGridView.Rows[row].Cells[col].Value == DBNull.Value ? string.Empty : dataGridView.Rows[row].Cells[col].Value.ToString();
                        if (data[count] != "---")
                        {
                            data[count] = data[count].Substring(4);
                        }
                        count++;
                    }
                }
                return data;
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"品种设定  测试模式 获取 通道映射表格 数据 失败", ex);
                return null;
            }

        }

        #endregion
        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_OK_Click(object sender, EventArgs e)
        {
            try
            {
                TestModeInfo testModeInfo = new TestModeInfo();
                testModeInfo._SiteData = GetDataGridViewData();
                ///通道映射是否改变
                bool siteDataChanged = testModeInfo._SiteData.SequenceEqual(HandlerInfo.Instance._VarietySettingInfo._TestMode._SiteData);

                testModeInfo._PicSleIndex = _CurrentImageIndex;

                if (short.TryParse(label_CurCheckCarType.Text.Split('X')[0], out short CarRow))
                {
                    testModeInfo._TestRow = CarRow;
                }
                if (short.TryParse(label_CurCheckCarType.Text.Split('X')[1], out short CarCol))
                {
                    testModeInfo._TestCol = CarCol;
                }

                if (int.TryParse(textBox_Yoffset.Text, out int yOffset))
                {
                    testModeInfo._ColOffset = yOffset;
                }

                if (int.TryParse(textBox_Xoffset.Text, out int xOffset))
                {
                    testModeInfo._RowOffset = xOffset;
                }

                if (radioButton_UseTwoCar.Checked)
                {
                    testModeInfo._UseCarType = TestModeInfo_UseCarType.USETWO;
                }
                else if (radioButton_OnlyUseA.Checked)
                {
                    testModeInfo._UseCarType = TestModeInfo_UseCarType.USEFront;
                }
                else if (radioButton_OnlyUseB.Checked)
                {
                    testModeInfo._UseCarType = TestModeInfo_UseCarType.USEBack;
                }
                else
                {
                    testModeInfo._UseCarType = TestModeInfo_UseCarType.Unknown;
                }
                if (testModeInfo._测试位检查 != null && testModeInfo._测试位检查.Length >= 4)
                {
                    testModeInfo._测试位检查[0] = checkBox_S1.Checked;
                    testModeInfo._测试位检查[1] = checkBox_S2.Checked;
                    testModeInfo._测试位检查[2] = checkBox_S3.Checked;
                    testModeInfo._测试位检查[3] = checkBox_S4.Checked;
                }
                if (int.TryParse(textBox_time.Text, out int checkTime))
                {
                    testModeInfo._测试位检查_time = checkTime;
                }
                if (int.TryParse(textBox_CylinderNum.Text, out int sensorNum))
                {
                    testModeInfo._测试位检查_SensorNum = sensorNum;
                }
                if (testModeInfo._浮动检查传感器 != null && testModeInfo._浮动检查传感器.Length >= 8)
                {
                    testModeInfo._浮动检查传感器[0] = checkBox1.Checked;
                    testModeInfo._浮动检查传感器[1] = checkBox2.Checked;
                    testModeInfo._浮动检查传感器[2] = checkBox3.Checked;
                    testModeInfo._浮动检查传感器[3] = checkBox4.Checked;
                    testModeInfo._浮动检查传感器[4] = checkBox5.Checked;
                    testModeInfo._浮动检查传感器[5] = checkBox6.Checked;
                    testModeInfo._浮动检查传感器[6] = checkBox7.Checked;
                    testModeInfo._浮动检查传感器[7] = checkBox8.Checked;
                }
                HandlerInfo.Instance._VarietySettingInfo._TestMode = testModeInfo;
                HandlerInfo.Instance.SaveVarietySettingInfo();
                if (_SiteData.SequenceEqual(testModeInfo._SiteData) == false)
                {
                    TrayManager.GetInstance().m_FrontCarryLoadTray.OnSiteDataChanged();
                    TrayManager.GetInstance().m_BackCarryLoadTray.OnSiteDataChanged();
                }
                if (testModeInfo._TestCol != _TestCol || testModeInfo._TestRow != _TestRow)
                {
                    InitData();
                    TrayManager.GetInstance().InitTestAndCar();//这里可以初始化小车 测试通道行列改变，但是机构硬件改变了，肯定会重启软件的
                }
                SaveParameter(testModeInfo);
                if (siteDataChanged == false)
                {
                    TestChannelChanged?.Invoke();
                }
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"品种设定  测试模式 保存 数据 失败", ex);
            }

        }

        private void TestModeView_VisibleChanged(object sender, EventArgs e)
        {
            _CurrentImageIndex = HandlerInfo.Instance._VarietySettingInfo._TestMode._PicSleIndex;
            ShowImage(_CurrentImageIndex);
        }

        private void SaveParameter(TestModeInfo Info)
        {
            if (Info._TestRow != VarInteface.GetInstance().GetDValue("检测模组行数") || Info._TestCol != VarInteface.GetInstance().GetDValue("检测模组列数"))
            {
                VarInteface.GetInstance().SetDValue("检测模组行数", Info._TestRow);
                VarInteface.GetInstance().SetDValue("检测模组列数", Info._TestCol);
                TrayManager.GetInstance().InitTestAndCar();
            }

            #region 后根据单压头测试还是双压头测试 保存
            string siteData = "";
            for (int i = 0; i < Info._SiteData.Length / 2; i++)
            {
                siteData += Info._SiteData[i] + ",";
            }
            siteData = siteData.Remove(siteData.Length - 1);
            VarInteface.GetInstance().SetCValue("前检测-通道映射信息", siteData);
            siteData = "";
            for (int i = Info._SiteData.Length / 2; i < Info._SiteData.Length; i++)
            {
                siteData += Info._SiteData[i] + ",";
            }
            siteData = siteData.Remove(siteData.Length - 1);
            VarInteface.GetInstance().SetCValue("后检测-通道映射信息", siteData);
            #endregion

            if (Info._UseCarType == TestModeInfo_UseCarType.USETWO)
            {
                VarInteface.GetInstance().SetDValue("禁用前检测", 0);
                VarInteface.GetInstance().SetDValue("禁用后检测", 0);
            }
            else if (Info._UseCarType == TestModeInfo_UseCarType.USEFront)
            {
                VarInteface.GetInstance().SetDValue("禁用前检测", 0);
                VarInteface.GetInstance().SetDValue("禁用后检测", 1);
            }
            else if (Info._UseCarType == TestModeInfo_UseCarType.USEBack)
            {
                VarInteface.GetInstance().SetDValue("禁用前检测", 1);
                VarInteface.GetInstance().SetDValue("禁用后检测", 0);
            } 
        }

        private void textBox_Xoffset_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                TextBoxKeyPressHelper.Instance.TextBox_Decimal_KeyPress(sender, e); 
            }
            catch (System.Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"textBox_Xoffset_KeyPress异常", ex);
            }
        }
    }
}
