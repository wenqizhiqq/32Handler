namespace HandlerUI.品种设定.UI
{
    partial class TestMode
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TestMode));
            this.testModeView1 = new HandlerUI.品种设定.Control.TestModeView();
            this.SuspendLayout();
            // 
            // testModeView1
            // 
            this.testModeView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.testModeView1.Location = new System.Drawing.Point(0, 0);
            this.testModeView1.Name = "testModeView1";
            this.testModeView1.Size = new System.Drawing.Size(947, 494);
            this.testModeView1.TabIndex = 0;
            // 
            // TestMode
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(947, 494);
            this.Controls.Add(this.testModeView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TestMode";
            this.Text = "测试位设定";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TestMode_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private HandlerUI.品种设定.Control.TestModeView testModeView1;
    }
}