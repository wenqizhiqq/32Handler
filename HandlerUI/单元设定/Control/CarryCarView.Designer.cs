namespace HandlerUI.单元设定.Control
{
    partial class CarryCarView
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.carryCarSingleView1 = new HandlerUI.单元设定.Control.CarryCarSingleView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.carryCarSingleView2 = new HandlerUI.单元设定.Control.CarryCarSingleView();
            this.button1 = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(368, 132);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.carryCarSingleView1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(360, 106);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "上料";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // carryCarSingleView1
            // 
            this.carryCarSingleView1.Location = new System.Drawing.Point(3, 3);
            this.carryCarSingleView1.Name = "carryCarSingleView1";
            this.carryCarSingleView1.Size = new System.Drawing.Size(358, 109);
            this.carryCarSingleView1.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.carryCarSingleView2);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(360, 106);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "下料";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // carryCarSingleView2
            // 
            this.carryCarSingleView2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carryCarSingleView2.Location = new System.Drawing.Point(3, 3);
            this.carryCarSingleView2.Name = "carryCarSingleView2";
            this.carryCarSingleView2.Size = new System.Drawing.Size(354, 100);
            this.carryCarSingleView2.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("宋体", 13F, System.Drawing.FontStyle.Bold);
            this.button1.Location = new System.Drawing.Point(148, 138);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 34);
            this.button1.TabIndex = 1;
            this.button1.Text = "应用";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // CarryCarView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.button1);
            this.Controls.Add(this.tabControl1);
            this.Name = "CarryCarView";
            this.Size = new System.Drawing.Size(371, 180);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private CarryCarSingleView carryCarSingleView1;
        private CarryCarSingleView carryCarSingleView2;
        private System.Windows.Forms.Button button1;
    }
}
