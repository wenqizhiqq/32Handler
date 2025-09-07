namespace HandlerUI.状态显示.UI
{
    partial class ULoadRegion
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
            this.uLoadRegionView1 = new HandlerUI.状态显示.Control.ULoadRegionView();
            this.SuspendLayout();
            // 
            // uLoadRegionView1
            // 
            this.uLoadRegionView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uLoadRegionView1.Location = new System.Drawing.Point(0, 0);
            this.uLoadRegionView1.Name = "uLoadRegionView1";
            this.uLoadRegionView1.Size = new System.Drawing.Size(565, 540);
            this.uLoadRegionView1.TabIndex = 0;
            // 
            // ULoadRegion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(565, 540);
            this.Controls.Add(this.uLoadRegionView1);
            this.Name = "ULoadRegion";
            this.Text = "ULoadRegion";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.LoadRegion_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private Control.ULoadRegionView uLoadRegionView1;
    }
}