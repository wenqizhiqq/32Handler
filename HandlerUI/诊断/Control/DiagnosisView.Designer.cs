namespace HandlerUI.诊断.Control
{
    partial class DiagnosisView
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
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.diag_LoadULoadArm_LoadArm = new HandlerUI.诊断.Control.Diag_LoadULoadArm();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.diag_LoadULoadArm_ULoadArm = new HandlerUI.诊断.Control.Diag_LoadULoadArm();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.testArea1 = new HandlerUI.诊断.Control.TestArea();
            this.tabControl1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1106, 623);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.diag_LoadULoadArm_LoadArm);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1098, 597);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "上料臂";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // diag_LoadULoadArm_LoadArm
            // 
            this.diag_LoadULoadArm_LoadArm._ArmType = HandlerUI.诊断.Control.DiagnosisView_ArmType.LoadArm;
            this.diag_LoadULoadArm_LoadArm._LoadTrayName = new string[] {
        "预温盘1",
        "预温盘2",
        "上料盘",
        "小车A",
        "小车B",
        "清洁盘"};
            this.diag_LoadULoadArm_LoadArm._ULoadTrayName = new string[] {
        "小车A",
        "小车B",
        "手动盘1",
        "自动盘1",
        "手动盘2",
        "自动盘2",
        "手动盘3",
        "自动盘3"};
            this.diag_LoadULoadArm_LoadArm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.diag_LoadULoadArm_LoadArm.Location = new System.Drawing.Point(3, 3);
            this.diag_LoadULoadArm_LoadArm.Name = "diag_LoadULoadArm_LoadArm";
            this.diag_LoadULoadArm_LoadArm.Size = new System.Drawing.Size(1092, 591);
            this.diag_LoadULoadArm_LoadArm.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.diag_LoadULoadArm_ULoadArm);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1098, 597);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "下料臂";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // diag_LoadULoadArm_ULoadArm
            // 
            this.diag_LoadULoadArm_ULoadArm._ArmType = HandlerUI.诊断.Control.DiagnosisView_ArmType.LoadArm;
            this.diag_LoadULoadArm_ULoadArm._LoadTrayName = new string[] {
        "预温盘1",
        "预温盘2",
        "上料盘",
        "小车A",
        "小车B",
        "清洁盘"};
            this.diag_LoadULoadArm_ULoadArm._ULoadTrayName = new string[] {
        "小车A",
        "小车B",
        "手动盘1",
        "自动盘1",
        "手动盘2",
        "自动盘2",
        "手动盘3",
        "自动盘3"};
            this.diag_LoadULoadArm_ULoadArm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.diag_LoadULoadArm_ULoadArm.Location = new System.Drawing.Point(3, 3);
            this.diag_LoadULoadArm_ULoadArm.Name = "diag_LoadULoadArm_ULoadArm";
            this.diag_LoadULoadArm_ULoadArm.Size = new System.Drawing.Size(1092, 591);
            this.diag_LoadULoadArm_ULoadArm.TabIndex = 0;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.testArea1);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(1098, 597);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "测试区域";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // testArea1
            // 
            this.testArea1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.testArea1.Location = new System.Drawing.Point(0, 0);
            this.testArea1.Name = "testArea1";
            this.testArea1.Size = new System.Drawing.Size(1098, 597);
            this.testArea1.TabIndex = 0;
            // 
            // DiagnosisView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabControl1);
            this.Name = "DiagnosisView";
            this.Size = new System.Drawing.Size(1106, 623);
            this.tabControl1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private Diag_LoadULoadArm diag_LoadULoadArm_LoadArm;
        private Diag_LoadULoadArm diag_LoadULoadArm_ULoadArm;
        private TestArea testArea1;
    }
}
