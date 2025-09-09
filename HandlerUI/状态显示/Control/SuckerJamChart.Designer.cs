namespace HandlerUI.状态显示.Control
{
    partial class SuckerJamChart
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
            this.p_all = new Sunny.UI.UIPanel();
            this.SuspendLayout();
            // 
            // p_all
            // 
            this.p_all.Dock = System.Windows.Forms.DockStyle.Fill;
            this.p_all.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.p_all.Location = new System.Drawing.Point(0, 0);
            this.p_all.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.p_all.MinimumSize = new System.Drawing.Size(1, 1);
            this.p_all.Name = "p_all";
            this.p_all.Size = new System.Drawing.Size(937, 595);
            this.p_all.TabIndex = 33;
            this.p_all.Text = null;
            this.p_all.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // SuckerJamChart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.p_all);
            this.Name = "SuckerJamChart";
            this.Size = new System.Drawing.Size(937, 595);
            this.ResumeLayout(false);

        }

        #endregion
        private Sunny.UI.UIPanel p_all;
    }
}
