namespace HandlerUI.状态显示.UI
{
    partial class SuckerJamChartForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SuckerJamChartForm));
            this.uiTabControl1 = new Sunny.UI.UITabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.p_all = new Sunny.UI.UIPanel();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.p_InArm = new Sunny.UI.UIPanel();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.p_Index = new Sunny.UI.UIPanel();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.p_OutArm = new Sunny.UI.UIPanel();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.p_shuttle = new Sunny.UI.UIPanel();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.p_trayArm = new Sunny.UI.UIPanel();
            this.tab_all = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dt_end_time = new Sunny.UI.UIDatetimePicker();
            this.dt_start_time = new Sunny.UI.UIDatetimePicker();
            this.btn_search = new Sunny.UI.UISymbolButton();
            this.lb_z = new Sunny.UI.UILabel();
            this.lb_time = new Sunny.UI.UILabel();
            this.uiTabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.tabPage6.SuspendLayout();
            this.tab_all.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiTabControl1
            // 
            this.uiTabControl1.Controls.Add(this.tabPage1);
            this.uiTabControl1.Controls.Add(this.tabPage2);
            this.uiTabControl1.Controls.Add(this.tabPage3);
            this.uiTabControl1.Controls.Add(this.tabPage4);
            this.uiTabControl1.Controls.Add(this.tabPage5);
            this.uiTabControl1.Controls.Add(this.tabPage6);
            this.uiTabControl1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uiTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTabControl1.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.uiTabControl1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiTabControl1.ItemSize = new System.Drawing.Size(150, 40);
            this.uiTabControl1.Location = new System.Drawing.Point(3, 3);
            this.uiTabControl1.MainPage = "";
            this.uiTabControl1.MenuStyle = Sunny.UI.UIMenuStyle.Custom;
            this.uiTabControl1.Name = "uiTabControl1";
            this.uiTabControl1.SelectedIndex = 0;
            this.uiTabControl1.Size = new System.Drawing.Size(1028, 594);
            this.uiTabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.uiTabControl1.TabBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.uiTabControl1.TabIndex = 35;
            this.uiTabControl1.TabSelectedColor = System.Drawing.Color.Gainsboro;
            this.uiTabControl1.TabUnSelectedColor = System.Drawing.Color.Azure;
            this.uiTabControl1.TabUnSelectedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiTabControl1.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiTabControl1.SelectedIndexChanged += new System.EventHandler(this.uiTabControl1_SelectedIndexChanged);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.p_all);
            this.tabPage1.Location = new System.Drawing.Point(0, 40);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(1028, 554);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "All";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // p_all
            // 
            this.p_all.Dock = System.Windows.Forms.DockStyle.Fill;
            this.p_all.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.p_all.Location = new System.Drawing.Point(0, 0);
            this.p_all.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.p_all.MinimumSize = new System.Drawing.Size(1, 1);
            this.p_all.Name = "p_all";
            this.p_all.Size = new System.Drawing.Size(1028, 554);
            this.p_all.TabIndex = 33;
            this.p_all.Text = null;
            this.p_all.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.p_InArm);
            this.tabPage2.Location = new System.Drawing.Point(0, 40);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(1028, 554);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "InArm";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // p_InArm
            // 
            this.p_InArm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.p_InArm.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.p_InArm.Location = new System.Drawing.Point(0, 0);
            this.p_InArm.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.p_InArm.MinimumSize = new System.Drawing.Size(1, 1);
            this.p_InArm.Name = "p_InArm";
            this.p_InArm.Size = new System.Drawing.Size(1028, 554);
            this.p_InArm.TabIndex = 34;
            this.p_InArm.Text = null;
            this.p_InArm.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.p_Index);
            this.tabPage3.Location = new System.Drawing.Point(0, 40);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(1028, 554);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Index";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // p_Index
            // 
            this.p_Index.Dock = System.Windows.Forms.DockStyle.Fill;
            this.p_Index.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.p_Index.Location = new System.Drawing.Point(0, 0);
            this.p_Index.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.p_Index.MinimumSize = new System.Drawing.Size(1, 1);
            this.p_Index.Name = "p_Index";
            this.p_Index.Size = new System.Drawing.Size(1028, 554);
            this.p_Index.TabIndex = 34;
            this.p_Index.Text = null;
            this.p_Index.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.p_OutArm);
            this.tabPage4.Location = new System.Drawing.Point(0, 40);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(1028, 554);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "OutArm";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // p_OutArm
            // 
            this.p_OutArm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.p_OutArm.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.p_OutArm.Location = new System.Drawing.Point(0, 0);
            this.p_OutArm.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.p_OutArm.MinimumSize = new System.Drawing.Size(1, 1);
            this.p_OutArm.Name = "p_OutArm";
            this.p_OutArm.Size = new System.Drawing.Size(1028, 554);
            this.p_OutArm.TabIndex = 34;
            this.p_OutArm.Text = null;
            this.p_OutArm.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.p_shuttle);
            this.tabPage5.Location = new System.Drawing.Point(0, 40);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Size = new System.Drawing.Size(1028, 554);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "Shuttle";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // p_shuttle
            // 
            this.p_shuttle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.p_shuttle.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.p_shuttle.Location = new System.Drawing.Point(0, 0);
            this.p_shuttle.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.p_shuttle.MinimumSize = new System.Drawing.Size(1, 1);
            this.p_shuttle.Name = "p_shuttle";
            this.p_shuttle.Size = new System.Drawing.Size(1028, 554);
            this.p_shuttle.TabIndex = 34;
            this.p_shuttle.Text = null;
            this.p_shuttle.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this.p_trayArm);
            this.tabPage6.Location = new System.Drawing.Point(0, 40);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Size = new System.Drawing.Size(1028, 554);
            this.tabPage6.TabIndex = 5;
            this.tabPage6.Text = "TrayArm";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // p_trayArm
            // 
            this.p_trayArm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.p_trayArm.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.p_trayArm.Location = new System.Drawing.Point(0, 0);
            this.p_trayArm.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.p_trayArm.MinimumSize = new System.Drawing.Size(1, 1);
            this.p_trayArm.Name = "p_trayArm";
            this.p_trayArm.Size = new System.Drawing.Size(1028, 554);
            this.p_trayArm.TabIndex = 35;
            this.p_trayArm.Text = null;
            this.p_trayArm.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tab_all
            // 
            this.tab_all.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.tab_all.ColumnCount = 1;
            this.tab_all.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tab_all.Controls.Add(this.uiTabControl1, 0, 1);
            this.tab_all.Controls.Add(this.panel1, 0, 0);
            this.tab_all.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tab_all.Location = new System.Drawing.Point(0, 0);
            this.tab_all.Name = "tab_all";
            this.tab_all.RowCount = 2;
            this.tab_all.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 0F));
            this.tab_all.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tab_all.Size = new System.Drawing.Size(1034, 600);
            this.tab_all.TabIndex = 36;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dt_end_time);
            this.panel1.Controls.Add(this.dt_start_time);
            this.panel1.Controls.Add(this.btn_search);
            this.panel1.Controls.Add(this.lb_z);
            this.panel1.Controls.Add(this.lb_time);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1028, 1);
            this.panel1.TabIndex = 36;
            // 
            // dt_end_time
            // 
            this.dt_end_time.DateFormat = "yyyy-MM-dd";
            this.dt_end_time.FillColor = System.Drawing.Color.White;
            this.dt_end_time.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dt_end_time.Location = new System.Drawing.Point(240, 13);
            this.dt_end_time.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dt_end_time.MaxLength = 10;
            this.dt_end_time.MinimumSize = new System.Drawing.Size(63, 0);
            this.dt_end_time.Name = "dt_end_time";
            this.dt_end_time.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.dt_end_time.Size = new System.Drawing.Size(116, 29);
            this.dt_end_time.SymbolDropDown = 61555;
            this.dt_end_time.SymbolNormal = 61555;
            this.dt_end_time.SymbolSize = 24;
            this.dt_end_time.TabIndex = 38;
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
            this.dt_start_time.Location = new System.Drawing.Point(91, 13);
            this.dt_start_time.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dt_start_time.MaxLength = 10;
            this.dt_start_time.MinimumSize = new System.Drawing.Size(63, 0);
            this.dt_start_time.Name = "dt_start_time";
            this.dt_start_time.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.dt_start_time.Size = new System.Drawing.Size(119, 29);
            this.dt_start_time.SymbolDropDown = 61555;
            this.dt_start_time.SymbolNormal = 61555;
            this.dt_start_time.SymbolSize = 24;
            this.dt_start_time.TabIndex = 39;
            this.dt_start_time.Text = "2025-06-26";
            this.dt_start_time.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.dt_start_time.Value = new System.DateTime(2025, 6, 26, 0, 0, 0, 0);
            this.dt_start_time.Watermark = "";
            // 
            // btn_search
            // 
            this.btn_search.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_search.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_search.Location = new System.Drawing.Point(384, 7);
            this.btn_search.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new System.Drawing.Size(100, 38);
            this.btn_search.Symbol = 61442;
            this.btn_search.TabIndex = 37;
            this.btn_search.Text = "查找";
            this.btn_search.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            // 
            // lb_z
            // 
            this.lb_z.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lb_z.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_z.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lb_z.Location = new System.Drawing.Point(216, 17);
            this.lb_z.Name = "lb_z";
            this.lb_z.Size = new System.Drawing.Size(17, 22);
            this.lb_z.TabIndex = 35;
            this.lb_z.Text = "-";
            this.lb_z.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_time
            // 
            this.lb_time.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lb_time.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_time.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lb_time.Location = new System.Drawing.Point(12, 16);
            this.lb_time.Name = "lb_time";
            this.lb_time.Size = new System.Drawing.Size(74, 22);
            this.lb_time.TabIndex = 36;
            this.lb_time.Text = "起止时间";
            this.lb_time.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // SuckerJamChartForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1034, 600);
            this.Controls.Add(this.tab_all);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SuckerJamChartForm";
            this.Text = "Sucker Jam Chart";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SuckerJamChartForm_FormClosing);
            this.Load += new System.EventHandler(this.SuckerJamChartForm_Load);
            this.uiTabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.tabPage5.ResumeLayout(false);
            this.tabPage6.ResumeLayout(false);
            this.tab_all.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UITabControl uiTabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private Sunny.UI.UIPanel p_all;
        private System.Windows.Forms.TabPage tabPage2;
        private Sunny.UI.UIPanel p_InArm;
        private System.Windows.Forms.TabPage tabPage3;
        private Sunny.UI.UIPanel p_Index;
        private System.Windows.Forms.TabPage tabPage4;
        private Sunny.UI.UIPanel p_OutArm;
        private System.Windows.Forms.TabPage tabPage5;
        private Sunny.UI.UIPanel p_shuttle;
        private System.Windows.Forms.TabPage tabPage6;
        private Sunny.UI.UIPanel p_trayArm;
        private System.Windows.Forms.TableLayoutPanel tab_all;
        private System.Windows.Forms.Panel panel1;
        private Sunny.UI.UIDatetimePicker dt_end_time;
        private Sunny.UI.UIDatetimePicker dt_start_time;
        private Sunny.UI.UISymbolButton btn_search;
        private Sunny.UI.UILabel lb_z;
        private Sunny.UI.UILabel lb_time;
    }
}