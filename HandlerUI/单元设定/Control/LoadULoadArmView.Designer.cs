namespace HandlerUI.单元设定.Control
{
    partial class LoadULoadArmView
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
            this.loadULoadArmView_Load = new HandlerUI.单元设定.Control.LoadULoadArmSingleView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.loadULoadArmView_ULoad = new HandlerUI.单元设定.Control.LoadULoadArmSingleView();
            this.button_Ok = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(558, 346);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.loadULoadArmView_Load);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(550, 320);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "上料";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // loadULoadArmView_Load
            // 
            this.loadULoadArmView_Load.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loadULoadArmView_Load.Location = new System.Drawing.Point(3, 3);
            this.loadULoadArmView_Load.Name = "loadULoadArmView_Load";
            this.loadULoadArmView_Load.Size = new System.Drawing.Size(544, 314);
            this.loadULoadArmView_Load.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.loadULoadArmView_ULoad);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(550, 320);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "下料";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // loadULoadArmView_ULoad
            // 
            this.loadULoadArmView_ULoad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loadULoadArmView_ULoad.Location = new System.Drawing.Point(3, 3);
            this.loadULoadArmView_ULoad.Name = "loadULoadArmView_ULoad";
            this.loadULoadArmView_ULoad.Size = new System.Drawing.Size(544, 314);
            this.loadULoadArmView_ULoad.TabIndex = 0;
            // 
            // button_Ok
            // 
            this.button_Ok.Font = new System.Drawing.Font("宋体", 13F, System.Drawing.FontStyle.Bold);
            this.button_Ok.Location = new System.Drawing.Point(214, 352);
            this.button_Ok.Name = "button_Ok";
            this.button_Ok.Size = new System.Drawing.Size(100, 34);
            this.button_Ok.TabIndex = 1;
            this.button_Ok.Text = "应用";
            this.button_Ok.UseVisualStyleBackColor = true;
            this.button_Ok.Click += new System.EventHandler(this.button_Ok_Click);
            // 
            // LoadULoadArmView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.button_Ok);
            this.Controls.Add(this.tabControl1);
            this.Name = "LoadULoadArmView";
            this.Size = new System.Drawing.Size(558, 392);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private LoadULoadArmSingleView loadULoadArmView_Load;
        private LoadULoadArmSingleView loadULoadArmView_ULoad;
        private System.Windows.Forms.Button button_Ok;
    }
}
