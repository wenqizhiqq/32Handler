using HandlerData.FileOperation;
using HandlerData.Materials;
using HandlerData.Nozzles;
using HandlerData.Trays;
using HandlerData.UIData;
using HandlerDB;
using HandlerLog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HandlerUI.状态显示.Control
{
    public partial class TrayView : UserControl
    {
        /// <summary>
        /// 框选 物料事件 true 插入物料 false 删除物料
        /// </summary>
        /// <param name="PosList"></param>
        /// <param name="status"></param>
        public delegate void EnableTrayPos(List<short> PosList, bool status); 
        private EnableTrayPos enableTrayPos { get; set; }
        private bool isMouseDown { get; set; } = false;
        private Point mouseDownPoint { get; set; }
        private Rectangle selectionRect { get; set; } = Rectangle.Empty;
        //private double _btnHeight = 6;
        //private double _btnWidth = 10;
        //private double _LableHeight => _btnHeight;
        //private double _LableWidth => _btnWidth;
        private int _borderSize { get; set; } = 2;
        private Padding _borderPadding = new Padding();
        private short _padding { get; set; } = 1;
        private short _row { get; set; }
        private short _col { get; set; }
        private short _lableFontSize { get; set; } = 5;
        /// <summary>
        /// 是否启用框选
        /// </summary>
        public bool _IsSelectBox { get; set; } = false;
        /// <summary>
        /// 删除的按钮
        /// </summary>
        private List<MaterialsBtn> _deletetedBtn { get; set; } = new List<MaterialsBtn>();
        /// <summary>
        /// 当前选中的按钮
        /// </summary>
        private List<MaterialsBtn> _selectedBtn { get; set; } = new List<MaterialsBtn>();
        /// <summary>
        /// 选中颜色
        /// </summary>
        private Color _selectedColor { get; set; } = Color.Red;
        /// <summary>
        ///有料颜色
        /// </summary>
        private Color _defaultColor { get; set; } = Color.DarkGreen;
        /// <summary>
        /// 删除颜色 无料颜色 
        /// </summary>
        private Color _deleteColor { get; set; } = Color.Gray;

        private object _MaterialSource { get; set; }

        private MaterialsBtn[,] _btnCache { get; set; }
        public TrayView() { InitializeComponent(); }
        /// <summary>
        /// 外部可重复调用 内部做了清理处理 ，但是考虑效率减少调用次数
        /// </summary>
        /// <param name="title"></param>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <param name="IsSelectBox"></param>
        public void SetParameter(string title, short row, short col, bool IsSelectBox = false)
        {
            _row = row;
            _col = col;
            _IsSelectBox = IsSelectBox;
            label_trayTitle.Text = title;
            _borderPadding.All = _padding;
            tableLayoutPanel.Width = this.Width;
            tableLayoutPanel.Height = this.Height - label_trayTitle.Height;
            // _btnWidth = ((tableLayoutPanel.Width) / (_col+1 ) - _padding * 3);
            //_btnHeight = ((tableLayoutPanel.Height) / (_row+1) - _padding * 3);
            _btnCache = new MaterialsBtn[row, col];
            Init();
            InitializeButtonGrid();
           
        }
        public void SetMaterialSource(object materialObject)
        {
            if (materialObject != null && ((materialObject is NozzleArray) ||(materialObject is AbstractTray)))
            {
                _MaterialSource = materialObject;
                if (_MaterialSource is AbstractTray) 
                {
                    ((AbstractTray)_MaterialSource).RegisterMaterialsChanged(OnMaterialsChanged);
                    RegistMaterialsDeleteOrInsertEvent(((AbstractTray)_MaterialSource).OnMaterialsDeleteOrInsert);
                }
                else if (_MaterialSource is NozzleArray) 
                {
                    ((NozzleArray)_MaterialSource).RegisterNozzleMaterialsChanged(OnMaterialsChanged);
                } 
            }
        }
        private void Init()
        {
            this.BackColor = Color.White;
        }
        public void UpdateTrayName(string newName)
        {
            label_trayTitle.Text = newName;
        }
        /// <summary>
        /// 所有按钮颜色恢复默认
        /// </summary>
        public void ResetAllBtnStatus()
        {
            foreach (var item in tableLayoutPanel.Controls)
            {
                if (item is MaterialsBtn)
                {
                    MaterialsBtn button = item as MaterialsBtn;
                    button.FlatAppearance.BorderColor = _defaultColor;
                }
            }
            this.Invalidate();
            _deletetedBtn.Clear();
        }
        public void RegistMaterialsDeleteOrInsertEvent(EnableTrayPos sevent)
        {
            enableTrayPos += sevent;
        }
        private void InitializeButtonGrid()
        {
            ClearTableLayoutPanel();
            tableLayoutPanel.RowCount = _row+1;  
            tableLayoutPanel.ColumnCount = _col+1; 
            tableLayoutPanel.MouseDown += TrayUI_MouseDown;
            tableLayoutPanel.MouseMove += TrayUI_MouseMove;
            tableLayoutPanel.MouseUp += TrayUI_MouseUp;
            float colWidth = 100f / (_col + 1);
            float rowWidth = 100f / (_row + 1 );
            tableLayoutPanel.RowStyles.Clear();
            tableLayoutPanel.ColumnStyles.Clear();

            for (int j = 0; j < _col + 1; j++)
            {
                Label colLabel = new Label();
                colLabel.TabStop = false;
                colLabel.Text = j == 0 ? "" : $"{j}";
                colLabel.TextAlign = ContentAlignment.MiddleCenter;
                colLabel.BackColor = Color.White;
                //colLabel.Height = (int)_LableHeight;
                //colLabel.Width = (int)_LableWidth;
                colLabel.Margin = _borderPadding;
                colLabel.Font = new Font("Arial", _lableFontSize);
                tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, colWidth));
                tableLayoutPanel.Controls.Add(colLabel, j, 0);
                colLabel.Dock = DockStyle.Fill;
            }

            for (int i = 0; i < _row; i++)
            {
                Label rowLabel = new Label();
                rowLabel.TabStop = false;
                rowLabel.Text = $"{i + 1}";
                rowLabel.Dock = DockStyle.Fill;
                rowLabel.TextAlign = ContentAlignment.MiddleCenter;
                rowLabel.BackColor = Color.White;
                //rowLabel.Height = (int)_LableHeight; 
                //rowLabel.Width = (int)_LableWidth;
                rowLabel.Margin = _borderPadding;
                rowLabel.Font = new Font("Arial", _lableFontSize);
                tableLayoutPanel.RowStyles.Add(new ColumnStyle(SizeType.Percent, rowWidth));
                tableLayoutPanel.Controls.Add(rowLabel, 0, i + 1);
                for (int j = 0; j < _col; j++)
                {
                    MaterialsBtn button = new MaterialsBtn(i + 1, j + 1);
                    button.setStyle();
                    button.TabStop = false;
                    button.Dock = DockStyle.Fill;
                    button.Name = $"{(i * _col) + j}";
                    //button.Height = (int)_btnHeight;
                    //button.Width = (int)_btnWidth;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = _borderSize;
                    button.FlatAppearance.BorderColor = _deleteColor; //默认无料
                    button.Margin = _borderPadding;
                    button.Padding = _borderPadding;
                    button.MouseDown += TrayUI_MouseDown;
                    button.MouseMove += TrayUI_MouseMove;
                    button.MouseUp += TrayUI_MouseUp;
                    tableLayoutPanel.RowStyles.Add(new ColumnStyle(SizeType.Percent, rowWidth));
                    tableLayoutPanel.Controls.Add(button, j + 1, i + 1);
                    _btnCache[i, j] = button;
                    _deletetedBtn.Add(button);
                }
            }
            tableLayoutPanel.RowCount += 1;
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 0.0001f));
            Label emptyRow = new Label();
            emptyRow.BackColor = this.BackColor;
            emptyRow.Dock = DockStyle.Fill;
            tableLayoutPanel.Controls.Add(emptyRow, 0, tableLayoutPanel.RowCount - 1);
            tableLayoutPanel.SetColumnSpan(emptyRow, tableLayoutPanel.ColumnCount);

            tableLayoutPanel.ColumnCount += 1;
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 0.0001f));
            Label emptyCol = new Label();
            emptyCol.BackColor = this.BackColor;
            emptyCol.Dock = DockStyle.Fill;
            tableLayoutPanel.Controls.Add(emptyCol, tableLayoutPanel.ColumnCount - 1, 0);
            tableLayoutPanel.SetRowSpan(emptyCol, tableLayoutPanel.RowCount - 1);
        }
        private void TrayUI_MouseDown(object sender, MouseEventArgs e)
        {
            if (!_IsSelectBox) { return; }
            isMouseDown = true;
            _selectedBtn.Clear();
            if (sender is MaterialsBtn button)
            {
                mouseDownPoint = button.Location;
            }
            else if (sender is TableLayoutPanel)
            {
                mouseDownPoint = e.Location;
            }
            selectionRect = Rectangle.Empty;
        }
        private void TrayUI_MouseMove(object sender, MouseEventArgs e)
        {
            if (isMouseDown)
            {
                _selectedBtn.Clear();
                Point currentInTable;
                if (sender is MaterialsBtn)
                {
                    currentInTable = tableLayoutPanel.PointToClient(System.Windows.Forms.Control.MousePosition);
                }
                else
                {
                    currentInTable = e.Location;
                }
                int x = Math.Min(mouseDownPoint.X, currentInTable.X);
                int y = Math.Min(mouseDownPoint.Y, currentInTable.Y);
                int width = Math.Abs(currentInTable.X - mouseDownPoint.X);
                int height = Math.Abs(currentInTable.Y - mouseDownPoint.Y);
                selectionRect = new Rectangle(x, y, width, height);

                foreach (var control in tableLayoutPanel.Controls)
                {
                    if (control is MaterialsBtn btn)
                    {
                        bool isSelected = selectionRect.IntersectsWith(btn.Bounds);

                        if (isSelected)
                        {
                            btn.FlatAppearance.BorderColor = _selectedColor;
                            if (!_selectedBtn.Contains(btn))
                            {
                                _selectedBtn.Add(btn);
                                //Console.WriteLine($"选中了 料盘： {label_trayTitle} 的第{btn._Row} 行第 {btn._Col}列");
                            }
                        }
                        else if (!_deletetedBtn.Contains(btn))
                        {
                            btn.FlatAppearance.BorderColor = _defaultColor;
                        }
                    }
                }
                this.Invalidate();
            }
        }
        private void TrayUI_MouseUp(object sender, MouseEventArgs e)
        {
            isMouseDown = false;
        }
        private void TrayUI_KeyDown(object sender, KeyEventArgs e)
        {
            if (!_IsSelectBox) { return; }
            if (e.KeyCode == Keys.Delete)
            {
                List<short> Poss = new List<short>();
                foreach (var item in _selectedBtn)
                {
                    if (!_deletetedBtn.Contains(item))
                    {
                        _deletetedBtn.Add(item);
                    }
                }
                foreach (var item in _deletetedBtn)
                {
                    MaterialsBtn button = item as MaterialsBtn;
                    Poss.Add(Convert.ToInt16(button.Name));
                    HLog.Instance.WriteLogUI($"人工操作 -> 通过界面,手动删除料盘：[{label_trayTitle.Text}] 第 [{Convert.ToInt16(button.Name)}]个物料");
                    button.FlatAppearance.BorderColor = _deleteColor;
                    button.ResetMaterialCarryInfo(false);
                }
                //enableTrayPos?.Invoke(Poss,false);
                if (enableTrayPos != null)
                {
                    var possCopy = Poss;
                    tableLayoutPanel.BeginInvoke(new Action(() => { enableTrayPos(possCopy, false); }));
                }
            }
            else if(e.KeyCode == Keys.Insert)
            {
                foreach (var item in _selectedBtn)
                {
                    if (_deletetedBtn.Contains(item))
                    {
                        _deletetedBtn.Remove(item);
                    }
                }
                List<short> Poss = new List<short>();
                foreach (var item in _selectedBtn)
                {
                    MaterialsBtn button = item as MaterialsBtn;
                    Poss.Add(Convert.ToInt16(button.Name));
                    HLog.Instance.WriteLogUI($"人工操作 -> 通过界面，手动插入料盘：[{label_trayTitle.Text}] 第 [{Convert.ToInt16(button.Name)}]个物料");
                    button.FlatAppearance.BorderColor = _defaultColor;
                    button.ResetMaterialCarryInfo(true);
                }
                //enableTrayPos?.Invoke(Poss, true);
                if (enableTrayPos != null)
                {
                    var possCopy = Poss;
                    tableLayoutPanel.BeginInvoke(new Action(() => { enableTrayPos(possCopy, true); }));
                }
            }
        }
        private void ClearTableLayoutPanel()
        {
            tableLayoutPanel.MouseDown -= TrayUI_MouseDown;
            tableLayoutPanel.MouseMove -= TrayUI_MouseMove;
            tableLayoutPanel.MouseUp -= TrayUI_MouseUp;
            var controlsToRemove = tableLayoutPanel.Controls.Cast<System.Windows.Forms.Control>().ToList();
            foreach (var control in controlsToRemove)
            {
                if (control is MaterialsBtn btn)
                {
                    btn.MouseDown -= TrayUI_MouseDown;
                    btn.MouseMove -= TrayUI_MouseMove;
                    btn.MouseUp -= TrayUI_MouseUp;
                }
                tableLayoutPanel.Controls.Remove(control);
                control.Dispose();
            }
            tableLayoutPanel.RowStyles.Clear();
            tableLayoutPanel.ColumnStyles.Clear();
            tableLayoutPanel.RowCount = 0;
            tableLayoutPanel.ColumnCount = 0;
        }

        public void OnMaterialsChanged()
        {
            if (_MaterialSource == null || _btnCache == null) return;
            if (tableLayoutPanel.InvokeRequired)
            {
                tableLayoutPanel.BeginInvoke(new Action(OnMaterialsChanged));
                return;
            }
            try
            {
                tableLayoutPanel.SuspendLayout();
                Material[,] materials = _MaterialSource is AbstractTray ? ((AbstractTray)_MaterialSource)._Materials : ((NozzleArray)_MaterialSource).GetNozzleMaterials();
                for (int row = 0; row < materials.GetLength(0) && row < _row; row++)  
                {
                    for (int col = 0; col < materials.GetLength(1) && col < _col; col++) 
                    {
                        MaterialsBtn btn = _btnCache[row, col];
                        if (btn == null) continue;
                        if (materials[row, col] == null)
                        {
                            btn.FlatAppearance.BorderColor = _deleteColor;
                            _deletetedBtn.Add(btn);
                            btn.ResetMaterialCarryInfo(false);
                        }
                        else
                        {
                            btn.FlatAppearance.BorderColor = _defaultColor;
                            short colnum = BinSettingInfo.GetColNumByTestResult(materials[row, col]._MaterialInfo._TestResult);
                            if (colnum != -1)
                            {
                                BinSettingInfo.TryGetValue(HandlerInfo.Instance._VarietySettingInfo._BinSettingInfo._OnLineInfo, 13, colnum, out object value);
                                if (value != null)
                                {
                                    string rgb = value.ToString();
                                    string[] rgbValues = rgb.Split(',');
                                    if (rgbValues.Length == 3)
                                    {
                                        if (byte.TryParse(rgbValues[0], out byte r) &&
                                            byte.TryParse(rgbValues[1], out byte g) &&
                                            byte.TryParse(rgbValues[2], out byte b))
                                        {
                                            if ((r == 255 && g == 255 && b == 255) == false)
                                            {
                                                btn.FlatAppearance.BorderColor = Color.FromArgb(r, g, b);
                                            }
                                        }
                                    }
                                }
                            }
                            btn._Info = materials[row, col]._MaterialInfo;
                            _deletetedBtn.Remove(btn);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error("TrayView 更新料盘显示状态时出现异常", ex);
            }
            finally 
            { 
                tableLayoutPanel.ResumeLayout(true); 
            }
        }
    }
}
