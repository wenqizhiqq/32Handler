using HandlerData.FileOperation;
using HandlerData.UIData;
using HandlerLog;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace HandlerUI.品种设定.Control
{
    public partial class BinSetingGrid : UserControl
    {
        // 行标题定义（不变）
        private readonly string[] _RowHeaders = {
            "连续次品", "连续好品", "复测", "良率报警1", "良率报警2",
            "良率报警3", "次品", "旋转台", "未使用", "Bin F%",
            "Bin数量", "测试座Bin%差别", "测试臂Bin%差别", "Bin颜色",
            "自动盘1", "自动盘2", "自动盘3", "固定盘1", "固定盘2", "固定盘3"
        };

        // 列标题定义（不变）
        private readonly string[] _ColumnHeaders = {
            " ", "NT", "0", "1", "2", "3", "4", "5", "6", "7",
            "8", "9", "10", "11", "12", "13", "14", "15", "16", "NG", "ER"
        };

        // 数据缓存（不变）
        private Dictionary<Tuple<int, int>, bool> _CheckBoxStates = new Dictionary<Tuple<int, int>, bool>();
        private Dictionary<Tuple<int, int>, Color> _CellColors = new Dictionary<Tuple<int, int>, Color>();
        private Dictionary<Tuple<int, int>, string> _CellStr = new Dictionary<Tuple<int, int>, string>();

        // 配置参数（不变）
        private int _colorRowIndex = -1;
        private const int COMBO_DROPDOWN_WIDTH = 18;
        private const int COLOR_BOX_MARGIN = 4;

        public BinSetingGrid()
        {
            InitializeComponent();
            InitializeDataGridView();
        }

        private void InitializeDataGridView()
        {
            try
            {
                _colorRowIndex = Array.IndexOf(_RowHeaders, "Bin颜色");

                // 表格基础设置（不变）
                dataGridView.AllowUserToOrderColumns = false;
                dataGridView.AllowUserToAddRows = false;
                dataGridView.AllowUserToDeleteRows = false;
                dataGridView.ReadOnly = false;
                dataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
                dataGridView.RowTemplate.Height = 25;
                dataGridView.AllowUserToResizeColumns = false;
                dataGridView.AllowUserToResizeRows = false;

                // 事件订阅（不变）
                dataGridView.CellClick += dataGridView_CellClick;
                dataGridView.CellDoubleClick += dataGridView_CellDoubleClick;
                dataGridView.CellPainting += dataGridView_CellPainting;
                dataGridView.CellEndEdit += dataGridView_CellEndEdit;
                dataGridView.EditingControlShowing += DataGridView_EditingControlShowing;

                // 添加列（不变）
                foreach (string header in _ColumnHeaders)
                {
                    DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn
                    {
                        HeaderText = header,
                    };
                    dataGridView.Columns.Add(column);
                }

                // 添加行（不变）
                foreach (string header in _RowHeaders)
                {
                    int rowIndex = dataGridView.Rows.Add();
                    dataGridView.Rows[rowIndex].Cells[0].Value = header;
                    dataGridView.Rows[rowIndex].Cells[0].ReadOnly = true;
                }

                // 初始化颜色行ComboBox（关键：不设置DropDownStyle，用默认值）
                if (_colorRowIndex != -1)
                {
                    for (int colIndex = 1; colIndex < dataGridView.Columns.Count; colIndex++)
                    {
                        DataGridViewComboBoxCell comboCell = new DataGridViewComboBoxCell();
                        comboCell.Items.Add(" "); // 仅占位显示下拉箭头
                        // 移除：comboCell.DropDownStyle = ...（用默认值 DropDown，避免状态冲突）
                        dataGridView.Rows[_colorRowIndex].Cells[colIndex] = comboCell;
                    }
                }

                // 行高列宽设置（不变）
                int rowHeight = (dataGridView.Height - dataGridView.ColumnHeadersHeight) / dataGridView.RowCount;
                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    row.Height = Math.Max(rowHeight, 25);
                }

                if (dataGridView.Columns.Count > 0)
                {
                    DataGridViewColumn firstColumn = dataGridView.Columns[0];
                    firstColumn.Width = 100;
                    firstColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    firstColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
                    firstColumn.DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Alignment = DataGridViewContentAlignment.MiddleCenter,
                    };

                    for (int i = 1; i < dataGridView.Columns.Count; i++)
                    {
                        dataGridView.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        dataGridView.Columns[i].FillWeight = 1;
                        dataGridView.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
                        dataGridView.Columns[i].DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Alignment = DataGridViewContentAlignment.MiddleCenter,
                        };
                    }
                }
                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    row.Height = ((dataGridView.Height - dataGridView.ColumnHeadersHeight) / dataGridView.RowCount);
                }
                dataGridView.RowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
                dataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error("初始化Bin设定表格异常", ex);
            }
        }

        #region 安全的ComboBox事件绑定与下拉控制
        private void DataGridView_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dataGridView.CurrentCell == null ||
                dataGridView.CurrentCell.RowIndex != _colorRowIndex ||
                dataGridView.CurrentCell.ColumnIndex <= 0)
                return;

            if (e.Control is ComboBox comboBox)
            {
                comboBox.DropDown -= ComboBox_DropDown;
                comboBox.DropDown += ComboBox_DropDown;
            }
        }

        private void ComboBox_DropDown(object sender, EventArgs e)
        {
            if (!(sender is ComboBox comboBox))
                return;
            try
            {
                if (comboBox.DroppedDown)
                {
                    comboBox.DroppedDown = false;
                }
                if (comboBox.DropDownStyle != ComboBoxStyle.Simple)
                {
                    comboBox.DropDownStyle = ComboBoxStyle.Simple;
                }
                if (dataGridView.CurrentCell == null)
                    return;

                int rowIndex = dataGridView.CurrentCell.RowIndex;
                int colIndex = dataGridView.CurrentCell.ColumnIndex;
                var cellKey = new Tuple<int, int>(rowIndex, colIndex);

                using (ColorDialog colorDialog = new ColorDialog())
                {
                    if (_CellColors.ContainsKey(cellKey))
                    {
                        colorDialog.Color = _CellColors[cellKey];
                    }

                    DialogResult dialogResult = colorDialog.ShowDialog();
                    if (dialogResult == DialogResult.OK)
                    {
                        if (_CellColors.ContainsKey(cellKey))
                            _CellColors[cellKey] = colorDialog.Color;
                        else
                            _CellColors.Add(cellKey, colorDialog.Color);

                        dataGridView.InvalidateCell(colIndex, rowIndex);
                        dataGridView.EndEdit();
                    }
                }
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error("ComboBox下拉处理异常", ex);
            }
        }
        #endregion

        #region 原有逻辑保留
        private void dataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // 保留原有逻辑
        }

        private void dataGridView_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex <= 0)
                return;

            if ((e.RowIndex >= 0 && e.RowIndex <= 8) || e.RowIndex == _colorRowIndex)
                return;

            var key = new Tuple<int, int>(e.RowIndex, e.ColumnIndex);
            string cellValue = dataGridView[e.ColumnIndex, e.RowIndex].Value?.ToString() ?? string.Empty;

            if (_CellStr.ContainsKey(key))
                _CellStr[key] = cellValue;
            else
                _CellStr.Add(key, cellValue);
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex <= 0)
                return;

            if (e.RowIndex >= 0 && e.RowIndex <= 8)
            {
                var key = new Tuple<int, int>(e.RowIndex, e.ColumnIndex);
                if (_CheckBoxStates.ContainsKey(key))
                    _CheckBoxStates[key] = !_CheckBoxStates[key];
                else
                    _CheckBoxStates[key] = true;

                dataGridView.InvalidateCell(e.ColumnIndex, e.RowIndex);
            }
        }

        private void dataGridView_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex <= 0)
                return;

            if (e.RowIndex >= 0 && e.RowIndex <= 8)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background |
                                    DataGridViewPaintParts.Border |
                                    DataGridViewPaintParts.SelectionBackground);

                int checkboxSize = 16;
                int x = e.CellBounds.Left + (e.CellBounds.Width - checkboxSize) / 2;
                int y = e.CellBounds.Top + (e.CellBounds.Height - checkboxSize) / 2;
                Rectangle checkboxRect = new Rectangle(x, y, checkboxSize, checkboxSize);

                var key = new Tuple<int, int>(e.RowIndex, e.ColumnIndex);
                bool isChecked = _CheckBoxStates.ContainsKey(key) && _CheckBoxStates[key];

                ControlPaint.DrawCheckBox(e.Graphics, checkboxRect,
                    isChecked ? ButtonState.Checked : ButtonState.Flat);

                e.Handled = true;
            }
            else if (e.RowIndex == _colorRowIndex)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All);

                var key = new Tuple<int, int>(e.RowIndex, e.ColumnIndex);
                if (_CellColors.ContainsKey(key))
                {
                    int colorBoxWidth = e.CellBounds.Width - COMBO_DROPDOWN_WIDTH - 2 * COLOR_BOX_MARGIN;
                    int colorBoxHeight = e.CellBounds.Height - 2 * COLOR_BOX_MARGIN;
                    colorBoxWidth = Math.Max(colorBoxWidth, 1);
                    colorBoxHeight = Math.Max(colorBoxHeight, 1);

                    Rectangle colorRect = new Rectangle(
                        e.CellBounds.Left + COLOR_BOX_MARGIN,
                        e.CellBounds.Top + COLOR_BOX_MARGIN,
                        colorBoxWidth,
                        colorBoxHeight);

                    e.Graphics.FillRectangle(new SolidBrush(_CellColors[key]), colorRect);
                    e.Graphics.DrawRectangle(Pens.Black, colorRect);
                }

                e.Handled = true;
            }
        }
        #endregion

        #region 数据加载与保存（不变）
        public void SetData(List<BinSettingGridInfo> rowDataList)
        {
            try
            {
                _CheckBoxStates.Clear();
                _CellColors.Clear();
                _CellStr.Clear();

                if (rowDataList == null)
                    return;

                foreach (var rowData in rowDataList)
                {
                    foreach (var column in rowData.ColumnData)
                    {
                        int colIndex = Array.IndexOf(_ColumnHeaders, column.Key);
                        if (colIndex <= 0)
                            continue;
                        var key = new Tuple<int, int>(rowData.RowIndex, colIndex);

                        if (rowData.RowIndex >= 0 && rowData.RowIndex <= 8)
                        {
                            if (column.Value is bool boolValue)
                            {
                                _CheckBoxStates[key] = boolValue;
                            }
                        }
                        else if (rowData.RowIndex == _colorRowIndex)
                        {
                            string colorStr = column.Value?.ToString() ?? string.Empty;
                            if (!string.IsNullOrEmpty(colorStr))
                            {
                                try
                                {
                                    string[] rgbValues = colorStr.Split(',');
                                    if (rgbValues.Length == 3)
                                    {
                                        int r = int.Parse(rgbValues[0].Trim());
                                        int g = int.Parse(rgbValues[1].Trim());
                                        int b = int.Parse(rgbValues[2].Trim());
                                        r = r < 0 ? 0 : (r > 255 ? 255 : r);
                                        g = g < 0 ? 0 : (g > 255 ? 255 : g);
                                        b = b < 0 ? 0 : (b > 255 ? 255 : b);
                                        _CellColors[key] = Color.FromArgb(r, g, b);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    HLog.Instance.WriteLogUI_Error($"解析颜色数据失败: {colorStr}", ex);
                                }
                            }
                        }
                        else
                        {
                            _CellStr[key] = column.Value?.ToString() ?? string.Empty;
                            dataGridView[colIndex, rowData.RowIndex].Value = _CellStr[key];
                        }
                    }
                }
                dataGridView.Invalidate();
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error("初始化Bin设定界面数据失败", ex);
            }
        }

        public List<BinSettingGridInfo> GetData()
        {
            try
            {
                List<BinSettingGridInfo> allRowData = new List<BinSettingGridInfo>();
                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    int rowIndex = row.Index;
                    if (rowIndex < 0 || rowIndex >= _RowHeaders.Length)
                        continue;
                    BinSettingGridInfo rowData = new BinSettingGridInfo
                    {
                        RowIndex = rowIndex,
                        RowName = _RowHeaders[rowIndex],
                        ColumnData = new Dictionary<string, object>()
                    };
                    for (int colIndex = 1; colIndex < _ColumnHeaders.Length; colIndex++)
                    {
                        string columnName = _ColumnHeaders[colIndex];
                        var key = new Tuple<int, int>(rowIndex, colIndex);

                        if (rowIndex >= 0 && rowIndex <= 8) 
                        {
                            rowData.ColumnData[columnName] = _CheckBoxStates.TryGetValue(key, out bool value) ? value : false;
                        }
                        else if (rowIndex == _colorRowIndex)
                        {
                            if (_CellColors.TryGetValue(key, out Color color))
                            {
                                rowData.ColumnData[columnName] = $"{color.R},{color.G},{color.B}";
                            }
                            else
                            {
                                rowData.ColumnData[columnName] = string.Empty;
                            }
                        }
                        else
                        {
                            if (_CellStr.TryGetValue(key, out string text) && !string.IsNullOrEmpty(text))
                            {
                                rowData.ColumnData[columnName] = text;
                            }
                            else
                            {
                                object cellValue = dataGridView[colIndex, rowIndex].Value;
                                rowData.ColumnData[columnName] = cellValue == DBNull.Value ? string.Empty : cellValue?.ToString() ?? string.Empty;
                            }
                        }
                    }
                    allRowData.Add(rowData);
                }
                return allRowData;
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error("保存bin设定数据失败", ex);
                return null;
            }
        }
        #endregion
    }
   
}