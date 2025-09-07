namespace HandlerUI.状态显示.Control
{
    partial class LoadRegionView
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.trayView_TempTray2 = new HandlerUI.状态显示.Control.TrayView();
            this.trayView_Load = new HandlerUI.状态显示.Control.TrayView();
            this.trayView_Clean = new HandlerUI.状态显示.Control.TrayView();
            this.trayView_TempTray1 = new HandlerUI.状态显示.Control.TrayView();
            this.trayView_LoadNozzleArray = new HandlerUI.状态显示.Control.TrayView();
            this.trayView_LoadRotate = new HandlerUI.状态显示.Control.TrayView();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Controls.Add(this.trayView_TempTray2, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.trayView_Load, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.trayView_Clean, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.trayView_TempTray1, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.trayView_LoadNozzleArray, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.trayView_LoadRotate, 3, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(667, 373);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // trayView_TempTray2
            // 
            this.trayView_TempTray2._IsSelectBox = false;
            this.trayView_TempTray2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trayView_TempTray2.Location = new System.Drawing.Point(335, 3);
            this.trayView_TempTray2.Name = "trayView_TempTray2";
            this.tableLayoutPanel1.SetRowSpan(this.trayView_TempTray2, 3);
            this.trayView_TempTray2.Size = new System.Drawing.Size(160, 367);
            this.trayView_TempTray2.TabIndex = 3;
            // 
            // trayView_Load
            // 
            this.trayView_Load._IsSelectBox = false;
            this.trayView_Load.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trayView_Load.Location = new System.Drawing.Point(3, 3);
            this.trayView_Load.Name = "trayView_Load";
            this.tableLayoutPanel1.SetRowSpan(this.trayView_Load, 3);
            this.trayView_Load.Size = new System.Drawing.Size(160, 367);
            this.trayView_Load.TabIndex = 0;
            // 
            // trayView_Clean
            // 
            this.trayView_Clean._IsSelectBox = false;
            this.trayView_Clean.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trayView_Clean.Location = new System.Drawing.Point(501, 3);
            this.trayView_Clean.Name = "trayView_Clean";
            this.trayView_Clean.Size = new System.Drawing.Size(163, 118);
            this.trayView_Clean.TabIndex = 1;
            // 
            // trayView_TempTray1
            // 
            this.trayView_TempTray1._IsSelectBox = false;
            this.trayView_TempTray1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trayView_TempTray1.Location = new System.Drawing.Point(169, 3);
            this.trayView_TempTray1.Name = "trayView_TempTray1";
            this.tableLayoutPanel1.SetRowSpan(this.trayView_TempTray1, 3);
            this.trayView_TempTray1.Size = new System.Drawing.Size(160, 367);
            this.trayView_TempTray1.TabIndex = 2;
            // 
            // trayView_LoadNozzleArray
            // 
            this.trayView_LoadNozzleArray._IsSelectBox = false;
            this.trayView_LoadNozzleArray.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trayView_LoadNozzleArray.Location = new System.Drawing.Point(501, 127);
            this.trayView_LoadNozzleArray.Name = "trayView_LoadNozzleArray";
            this.trayView_LoadNozzleArray.Size = new System.Drawing.Size(163, 118);
            this.trayView_LoadNozzleArray.TabIndex = 4;
            // 
            // trayView_LoadRotate
            // 
            this.trayView_LoadRotate._IsSelectBox = false;
            this.trayView_LoadRotate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trayView_LoadRotate.Location = new System.Drawing.Point(501, 251);
            this.trayView_LoadRotate.Name = "trayView_LoadRotate";
            this.trayView_LoadRotate.Size = new System.Drawing.Size(163, 119);
            this.trayView_LoadRotate.TabIndex = 5;
            // 
            // LoadRegionView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "LoadRegionView";
            this.Size = new System.Drawing.Size(667, 373);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private TrayView trayView_Load;
        private TrayView trayView_Clean;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private TrayView trayView_TempTray1;
        private TrayView trayView_TempTray2;
        private TrayView trayView_LoadNozzleArray;
        private TrayView trayView_LoadRotate;
    }
}
