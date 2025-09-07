namespace HandlerUI.状态显示.UI
{
    partial class TestRegion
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
            this.testRegionView1 = new HandlerUI.状态显示.Control.TestRegionView();
            this.SuspendLayout();
            // 
            // testRegionView1
            // 
            this.testRegionView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.testRegionView1.Location = new System.Drawing.Point(0, 0);
            this.testRegionView1.Name = "testRegionView1";
            this.testRegionView1.Size = new System.Drawing.Size(536, 209);
            this.testRegionView1.TabIndex = 0;
            // 
            // TestRegion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(536, 209);
            this.Controls.Add(this.testRegionView1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TestRegion";
            this.Text = "TestRegion";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TestRegion_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private Control.TestRegionView testRegionView1;
    }
}