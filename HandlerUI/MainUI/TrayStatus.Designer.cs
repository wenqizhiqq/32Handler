namespace HandlerUI
{
    partial class TrayStatus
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
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.label_TrayName = new System.Windows.Forms.Label();
            this.label_data = new System.Windows.Forms.Label();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.label_TrayName);
            this.flowLayoutPanel1.Controls.Add(this.label_data);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(64, 69);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // label_TrayName
            // 
            this.label_TrayName.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.label_TrayName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_TrayName.Location = new System.Drawing.Point(0, 0);
            this.label_TrayName.Margin = new System.Windows.Forms.Padding(0);
            this.label_TrayName.Name = "label_TrayName";
            this.label_TrayName.Size = new System.Drawing.Size(64, 20);
            this.label_TrayName.TabIndex = 0;
            this.label_TrayName.Text = "料盘名";
            this.label_TrayName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_data
            // 
            this.label_data.BackColor = System.Drawing.SystemColors.ControlDark;
            this.label_data.Location = new System.Drawing.Point(0, 20);
            this.label_data.Margin = new System.Windows.Forms.Padding(0);
            this.label_data.Name = "label_data";
            this.label_data.Size = new System.Drawing.Size(64, 49);
            this.label_data.TabIndex = 1;
            this.label_data.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TrayStatus
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.Controls.Add(this.flowLayoutPanel1);
            this.Name = "TrayStatus";
            this.Size = new System.Drawing.Size(64, 69);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label label_TrayName;
        private System.Windows.Forms.Label label_data;
    }
}
