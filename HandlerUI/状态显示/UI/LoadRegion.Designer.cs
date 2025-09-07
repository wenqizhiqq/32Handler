namespace HandlerUI.状态显示.UI
{
    partial class LoadRegion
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
            this.loadRegionView1 = new HandlerUI.状态显示.Control.LoadRegionView();
            this.SuspendLayout();
            // 
            // loadRegionView1
            // 
            this.loadRegionView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loadRegionView1.Location = new System.Drawing.Point(0, 0);
            this.loadRegionView1.Name = "loadRegionView1";
            this.loadRegionView1.Size = new System.Drawing.Size(677, 380);
            this.loadRegionView1.TabIndex = 0;
            // 
            // LoadRegion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(677, 380);
            this.Controls.Add(this.loadRegionView1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoadRegion";
            this.Text = "LoadRegion";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.LoadRegion_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private Control.LoadRegionView loadRegionView1;
    }
}