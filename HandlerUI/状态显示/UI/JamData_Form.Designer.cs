using HandlerUI.状态显示.Control; 

namespace HandlerUI.状态显示.UI
{
    partial class JamData_Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(JamData_Form));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.uiPanel1 = new Sunny.UI.UIPanel();
            this.data_jamstaitistics = new Sunny.UI.UIDataGridView();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Message = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Area = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.JamCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Percent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FirstOccurrence = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LastOccurrence = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.data_alarm = new Sunny.UI.UIDataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RecOver = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OperatorId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.uiPanel3 = new Sunny.UI.UIPanel();
            this.pagerControl1 = new PagerControl();
            this.uiPanel2 = new Sunny.UI.UIPanel();
            this.uicheck_lotid = new Sunny.UI.UICheckBox();
            this.cmb_jam = new Sunny.UI.UIComboBox();
            this.btnExport = new Sunny.UI.UIButton();
            this.dt_end_time = new Sunny.UI.UIDatetimePicker();
            this.dt_start_time = new Sunny.UI.UIDatetimePicker();
            this.btn_search = new Sunny.UI.UISymbolButton();
            this.txt_keyword = new Sunny.UI.UITextBox();
            this.lb_z = new Sunny.UI.UILabel();
            this.lb_time = new Sunny.UI.UILabel();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.lb_keyword = new Sunny.UI.UILabel();
            this.uipall_a = new Sunny.UI.UIPanel();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.tableLayoutPanel1.SuspendLayout();
            this.uiPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.data_jamstaitistics)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.data_alarm)).BeginInit();
            this.uiPanel3.SuspendLayout();
            this.uiPanel2.SuspendLayout();
            this.uipall_a.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.uiPanel1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.uiPanel3, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.uiPanel2, 0, 0);
            this.tableLayoutPanel1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1336, 706);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // uiPanel1
            // 
            this.uiPanel1.Controls.Add(this.data_jamstaitistics);
            this.uiPanel1.Controls.Add(this.data_alarm);
            this.uiPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiPanel1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPanel1.Location = new System.Drawing.Point(4, 65);
            this.uiPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel1.Name = "uiPanel1";
            this.uiPanel1.Size = new System.Drawing.Size(1328, 578);
            this.uiPanel1.TabIndex = 121;
            this.uiPanel1.Text = null;
            this.uiPanel1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // data_jamstaitistics
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.data_jamstaitistics.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.data_jamstaitistics.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.data_jamstaitistics.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.data_jamstaitistics.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.data_jamstaitistics.ColumnHeadersHeight = 32;
            this.data_jamstaitistics.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.data_jamstaitistics.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn5,
            this.Code,
            this.Message,
            this.Area,
            this.JamCount,
            this.TotalCount,
            this.Percent,
            this.FirstOccurrence,
            this.LastOccurrence});
            this.data_jamstaitistics.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(236)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.data_jamstaitistics.DefaultCellStyle = dataGridViewCellStyle3;
            this.data_jamstaitistics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.data_jamstaitistics.EnableHeadersVisualStyles = false;
            this.data_jamstaitistics.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.data_jamstaitistics.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(173)))), ((int)(((byte)(255)))));
            this.data_jamstaitistics.Location = new System.Drawing.Point(0, 0);
            this.data_jamstaitistics.Name = "data_jamstaitistics";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.data_jamstaitistics.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.data_jamstaitistics.RowHeadersVisible = false;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(236)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.data_jamstaitistics.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.data_jamstaitistics.RowTemplate.Height = 23;
            this.data_jamstaitistics.SelectedIndex = -1;
            this.data_jamstaitistics.Size = new System.Drawing.Size(1328, 578);
            this.data_jamstaitistics.TabIndex = 33;
            this.data_jamstaitistics.Visible = false;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Index";
            this.dataGridViewTextBoxColumn5.HeaderText = "序号";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.Width = 80;
            // 
            // Code
            // 
            this.Code.DataPropertyName = "Code";
            this.Code.HeaderText = "Code";
            this.Code.Name = "Code";
            this.Code.ReadOnly = true;
            this.Code.Visible = false;
            this.Code.Width = 140;
            // 
            // Message
            // 
            this.Message.DataPropertyName = "Message";
            this.Message.HeaderText = "Message";
            this.Message.Name = "Message";
            this.Message.ReadOnly = true;
            this.Message.Visible = false;
            this.Message.Width = 240;
            // 
            // Area
            // 
            this.Area.DataPropertyName = "Area";
            this.Area.HeaderText = "Area";
            this.Area.Name = "Area";
            this.Area.ReadOnly = true;
            this.Area.Width = 260;
            // 
            // JamCount
            // 
            this.JamCount.DataPropertyName = "JamCount";
            this.JamCount.HeaderText = "JamCount";
            this.JamCount.Name = "JamCount";
            this.JamCount.ReadOnly = true;
            this.JamCount.Width = 120;
            // 
            // TotalCount
            // 
            this.TotalCount.DataPropertyName = "TotalCount";
            this.TotalCount.HeaderText = "TotalCount";
            this.TotalCount.Name = "TotalCount";
            this.TotalCount.ReadOnly = true;
            this.TotalCount.Width = 120;
            // 
            // Percent
            // 
            this.Percent.DataPropertyName = "Percent";
            this.Percent.HeaderText = "Percent(%)";
            this.Percent.Name = "Percent";
            this.Percent.ReadOnly = true;
            this.Percent.Width = 120;
            // 
            // FirstOccurrence
            // 
            this.FirstOccurrence.DataPropertyName = "FirstOccurrence";
            this.FirstOccurrence.HeaderText = "FirstOccurrence";
            this.FirstOccurrence.Name = "FirstOccurrence";
            this.FirstOccurrence.ReadOnly = true;
            this.FirstOccurrence.Width = 200;
            // 
            // LastOccurrence
            // 
            this.LastOccurrence.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.LastOccurrence.DataPropertyName = "LastOccurrence";
            this.LastOccurrence.HeaderText = "LastOccurrence";
            this.LastOccurrence.Name = "LastOccurrence";
            this.LastOccurrence.ReadOnly = true;
            // 
            // data_alarm
            // 
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.data_alarm.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            this.data_alarm.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.data_alarm.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.data_alarm.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.data_alarm.ColumnHeadersHeight = 32;
            this.data_alarm.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.data_alarm.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn7,
            this.RecOver,
            this.OperatorId,
            this.dataGridViewTextBoxColumn9,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn6});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(236)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.data_alarm.DefaultCellStyle = dataGridViewCellStyle8;
            this.data_alarm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.data_alarm.EnableHeadersVisualStyles = false;
            this.data_alarm.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.data_alarm.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(173)))), ((int)(((byte)(255)))));
            this.data_alarm.Location = new System.Drawing.Point(0, 0);
            this.data_alarm.Name = "data_alarm";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.data_alarm.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.data_alarm.RowHeadersVisible = false;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(236)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.data_alarm.RowsDefaultCellStyle = dataGridViewCellStyle10;
            this.data_alarm.RowTemplate.Height = 23;
            this.data_alarm.SelectedIndex = -1;
            this.data_alarm.Size = new System.Drawing.Size(1328, 578);
            this.data_alarm.TabIndex = 33;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Index";
            this.dataGridViewTextBoxColumn1.HeaderText = "序号";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 80;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "LotId";
            this.dataGridViewTextBoxColumn2.HeaderText = "批次号";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Width = 240;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "ModModlule";
            this.dataGridViewTextBoxColumn3.HeaderText = "报警设备";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Width = 160;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Code";
            this.dataGridViewTextBoxColumn4.HeaderText = "错误编码";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.Width = 140;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "Duration";
            this.dataGridViewTextBoxColumn7.HeaderText = "持续时间";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            this.dataGridViewTextBoxColumn7.Width = 90;
            // 
            // RecOver
            // 
            this.RecOver.DataPropertyName = "RecOver";
            this.RecOver.HeaderText = "RecOver";
            this.RecOver.Name = "RecOver";
            this.RecOver.ReadOnly = true;
            // 
            // OperatorId
            // 
            this.OperatorId.DataPropertyName = "OperatorId";
            this.OperatorId.HeaderText = "OperatorId";
            this.OperatorId.Name = "OperatorId";
            this.OperatorId.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.DataPropertyName = "StartTime";
            this.dataGridViewTextBoxColumn9.HeaderText = "开始时间";
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.ReadOnly = true;
            this.dataGridViewTextBoxColumn9.Width = 180;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "EndTime";
            this.dataGridViewTextBoxColumn8.HeaderText = "结束时间";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            this.dataGridViewTextBoxColumn8.Width = 180;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn6.DataPropertyName = "Message";
            this.dataGridViewTextBoxColumn6.HeaderText = "报警明细";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // uiPanel3
            // 
            this.uiPanel3.Controls.Add(this.pagerControl1);
            this.uiPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiPanel3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPanel3.Location = new System.Drawing.Point(4, 653);
            this.uiPanel3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel3.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel3.Name = "uiPanel3";
            this.uiPanel3.Size = new System.Drawing.Size(1328, 48);
            this.uiPanel3.TabIndex = 35;
            this.uiPanel3.Text = null;
            this.uiPanel3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pagerControl1
            // 
            this.pagerControl1.CurrentPage = 1;
            this.pagerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pagerControl1.Location = new System.Drawing.Point(0, 0);
            this.pagerControl1.Margin = new System.Windows.Forms.Padding(737877632, 0, 737877632, 0);
            this.pagerControl1.Name = "pagerControl1";
            this.pagerControl1.PageSize = 20;
            this.pagerControl1.Size = new System.Drawing.Size(1328, 48);
            this.pagerControl1.TabIndex = 0;
            this.pagerControl1.TotalCount = 0;
            this.pagerControl1.TotalPages = 1;
            // 
            // uiPanel2
            // 
            this.uiPanel2.Controls.Add(this.uicheck_lotid);
            this.uiPanel2.Controls.Add(this.cmb_jam);
            this.uiPanel2.Controls.Add(this.btnExport);
            this.uiPanel2.Controls.Add(this.dt_end_time);
            this.uiPanel2.Controls.Add(this.dt_start_time);
            this.uiPanel2.Controls.Add(this.btn_search);
            this.uiPanel2.Controls.Add(this.txt_keyword);
            this.uiPanel2.Controls.Add(this.lb_z);
            this.uiPanel2.Controls.Add(this.lb_time);
            this.uiPanel2.Controls.Add(this.uiLabel1);
            this.uiPanel2.Controls.Add(this.lb_keyword);
            this.uiPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiPanel2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPanel2.Location = new System.Drawing.Point(4, 5);
            this.uiPanel2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel2.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel2.Name = "uiPanel2";
            this.uiPanel2.Size = new System.Drawing.Size(1328, 50);
            this.uiPanel2.TabIndex = 34;
            this.uiPanel2.Text = null;
            this.uiPanel2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uicheck_lotid
            // 
            this.uicheck_lotid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.uicheck_lotid.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uicheck_lotid.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uicheck_lotid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uicheck_lotid.Location = new System.Drawing.Point(8, 7);
            this.uicheck_lotid.MinimumSize = new System.Drawing.Size(1, 1);
            this.uicheck_lotid.Name = "uicheck_lotid";
            this.uicheck_lotid.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.uicheck_lotid.Size = new System.Drawing.Size(103, 29);
            this.uicheck_lotid.TabIndex = 123;
            this.uicheck_lotid.Text = "当前批次";
            // 
            // cmb_jam
            // 
            this.cmb_jam.DataSource = null;
            this.cmb_jam.FillColor = System.Drawing.Color.White;
            this.cmb_jam.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmb_jam.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.cmb_jam.Items.AddRange(new object[] {
            "请选择类型",
            "批次统计",
            "累计统计",
            "开机后统计",
            "模组统计"});
            this.cmb_jam.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.cmb_jam.Location = new System.Drawing.Point(456, 7);
            this.cmb_jam.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_jam.MinimumSize = new System.Drawing.Size(63, 0);
            this.cmb_jam.Name = "cmb_jam";
            this.cmb_jam.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.cmb_jam.Size = new System.Drawing.Size(133, 36);
            this.cmb_jam.SymbolSize = 24;
            this.cmb_jam.TabIndex = 122;
            this.cmb_jam.Text = "请选择类型";
            this.cmb_jam.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmb_jam.Watermark = "";
            this.cmb_jam.SelectedIndexChanged += new System.EventHandler(this.cmb_jam_SelectedIndexChanged);
            // 
            // btnExport
            // 
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.FillColor = System.Drawing.Color.Lavender;
            this.btnExport.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnExport.ForeColor = System.Drawing.Color.Black;
            this.btnExport.Location = new System.Drawing.Point(1132, 5);
            this.btnExport.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(100, 38);
            this.btnExport.TabIndex = 121;
            this.btnExport.Text = "Export";
            this.btnExport.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // dt_end_time
            // 
            this.dt_end_time.DateFormat = "yyyy-MM-dd";
            this.dt_end_time.FillColor = System.Drawing.Color.White;
            this.dt_end_time.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dt_end_time.Location = new System.Drawing.Point(882, 9);
            this.dt_end_time.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dt_end_time.MaxLength = 10;
            this.dt_end_time.MinimumSize = new System.Drawing.Size(63, 0);
            this.dt_end_time.Name = "dt_end_time";
            this.dt_end_time.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.dt_end_time.Size = new System.Drawing.Size(116, 29);
            this.dt_end_time.SymbolDropDown = 61555;
            this.dt_end_time.SymbolNormal = 61555;
            this.dt_end_time.SymbolSize = 24;
            this.dt_end_time.TabIndex = 34;
            this.dt_end_time.Text = "2025-06-26";
            this.dt_end_time.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.dt_end_time.Value = new System.DateTime(2025, 6, 26, 23, 59, 59, 0);
            this.dt_end_time.Watermark = "";
            // 
            // dt_start_time
            // 
            this.dt_start_time.DateFormat = "yyyy-MM-dd";
            this.dt_start_time.FillColor = System.Drawing.Color.White;
            this.dt_start_time.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dt_start_time.Location = new System.Drawing.Point(733, 9);
            this.dt_start_time.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dt_start_time.MaxLength = 10;
            this.dt_start_time.MinimumSize = new System.Drawing.Size(63, 0);
            this.dt_start_time.Name = "dt_start_time";
            this.dt_start_time.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.dt_start_time.Size = new System.Drawing.Size(119, 29);
            this.dt_start_time.SymbolDropDown = 61555;
            this.dt_start_time.SymbolNormal = 61555;
            this.dt_start_time.SymbolSize = 24;
            this.dt_start_time.TabIndex = 34;
            this.dt_start_time.Text = "2025-06-26";
            this.dt_start_time.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.dt_start_time.Value = new System.DateTime(2025, 6, 26, 0, 0, 0, 0);
            this.dt_start_time.Watermark = "";
            // 
            // btn_search
            // 
            this.btn_search.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_search.FillColor = System.Drawing.Color.Lavender;
            this.btn_search.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_search.ForeColor = System.Drawing.Color.Black;
            this.btn_search.Location = new System.Drawing.Point(1026, 5);
            this.btn_search.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new System.Drawing.Size(100, 38);
            this.btn_search.Symbol = 61442;
            this.btn_search.TabIndex = 31;
            this.btn_search.Text = "查找";
            this.btn_search.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_search.Click += new System.EventHandler(this.btn_search_Click);
            // 
            // txt_keyword
            // 
            this.txt_keyword.ButtonSymbolOffset = new System.Drawing.Point(0, 0);
            this.txt_keyword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_keyword.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txt_keyword.Location = new System.Drawing.Point(197, 7);
            this.txt_keyword.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_keyword.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_keyword.Name = "txt_keyword";
            this.txt_keyword.Padding = new System.Windows.Forms.Padding(5);
            this.txt_keyword.ShowText = false;
            this.txt_keyword.Size = new System.Drawing.Size(187, 34);
            this.txt_keyword.TabIndex = 30;
            this.txt_keyword.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_keyword.Watermark = "可输入批次号、Code编码、报警设备、报警明细模糊查询";
            // 
            // lb_z
            // 
            this.lb_z.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lb_z.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_z.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lb_z.Location = new System.Drawing.Point(858, 13);
            this.lb_z.Name = "lb_z";
            this.lb_z.Size = new System.Drawing.Size(17, 22);
            this.lb_z.TabIndex = 29;
            this.lb_z.Text = "-";
            this.lb_z.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_time
            // 
            this.lb_time.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lb_time.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_time.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lb_time.Location = new System.Drawing.Point(654, 12);
            this.lb_time.Name = "lb_time";
            this.lb_time.Size = new System.Drawing.Size(74, 22);
            this.lb_time.TabIndex = 29;
            this.lb_time.Text = "起止时间";
            this.lb_time.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel1
            // 
            this.uiLabel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.uiLabel1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel1.Location = new System.Drawing.Point(409, 13);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(40, 22);
            this.uiLabel1.TabIndex = 29;
            this.uiLabel1.Text = "类型";
            this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lb_keyword
            // 
            this.lb_keyword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lb_keyword.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_keyword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lb_keyword.Location = new System.Drawing.Point(132, 11);
            this.lb_keyword.Name = "lb_keyword";
            this.lb_keyword.Size = new System.Drawing.Size(58, 22);
            this.lb_keyword.TabIndex = 29;
            this.lb_keyword.Text = "关键字";
            this.lb_keyword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uipall_a
            // 
            this.uipall_a.Controls.Add(this.tableLayoutPanel1);
            this.uipall_a.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uipall_a.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uipall_a.Location = new System.Drawing.Point(0, 0);
            this.uipall_a.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uipall_a.MinimumSize = new System.Drawing.Size(1, 1);
            this.uipall_a.Name = "uipall_a";
            this.uipall_a.Size = new System.Drawing.Size(1336, 706);
            this.uipall_a.TabIndex = 121;
            this.uipall_a.Text = null;
            this.uipall_a.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem2});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(101, 26);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(100, 22);
            this.toolStripMenuItem2.Text = "简单";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.toolStripMenuItem2_Click);
            // 
            // JamData_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1336, 706);
            this.ContextMenuStrip = this.contextMenuStrip1;
            this.Controls.Add(this.uipall_a);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "JamData_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "报警日志统计记录";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.RecordData_Form_FormClosing);
            this.Load += new System.EventHandler(this.RecordData_Form_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.uiPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.data_jamstaitistics)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.data_alarm)).EndInit();
            this.uiPanel3.ResumeLayout(false);
            this.uiPanel2.ResumeLayout(false);
            this.uipall_a.ResumeLayout(false);
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private Sunny.UI.UIPanel uiPanel3;
        private Sunny.UI.UIPanel uiPanel2;
        private PagerControl pagerControl1;
        private Sunny.UI.UIDatetimePicker dt_start_time;
        private Sunny.UI.UISymbolButton btn_search;
        private Sunny.UI.UITextBox txt_keyword;
        private Sunny.UI.UILabel lb_time;
        private Sunny.UI.UILabel lb_keyword;
        private Sunny.UI.UIDatetimePicker dt_end_time;
        private Sunny.UI.UILabel lb_z;
        private Sunny.UI.UIDataGridView data_alarm;
        private Sunny.UI.UIButton btnExport;
        private Sunny.UI.UICheckBox uicheck_lotid;
        private Sunny.UI.UIComboBox cmb_jam;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UIDataGridView data_jamstaitistics;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn Message;
        private System.Windows.Forms.DataGridViewTextBoxColumn Area;
        private System.Windows.Forms.DataGridViewTextBoxColumn JamCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Percent;
        private System.Windows.Forms.DataGridViewTextBoxColumn FirstOccurrence;
        private System.Windows.Forms.DataGridViewTextBoxColumn LastOccurrence;
        private Sunny.UI.UIPanel uipall_a;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn RecOver;
        private System.Windows.Forms.DataGridViewTextBoxColumn OperatorId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
    }
}