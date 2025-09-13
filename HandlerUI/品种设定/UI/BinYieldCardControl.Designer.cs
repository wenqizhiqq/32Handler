namespace HandlerUI.品种设定.UI
{
    partial class BinYieldCardControl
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
            this.binYieldCardControlView1 = new HandlerUI.品种设定.Control.BinYieldCardControlView();
            this.SuspendLayout();
            // 
            // binYieldCardControlView1
            // 
            this.binYieldCardControlView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.binYieldCardControlView1.Location = new System.Drawing.Point(0, 0);
            this.binYieldCardControlView1.Name = "binYieldCardControlView1";
            this.binYieldCardControlView1.Size = new System.Drawing.Size(604, 448);
            this.binYieldCardControlView1.TabIndex = 0;
            // 
            // BinYieldCardControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(604, 448);
            this.Controls.Add(this.binYieldCardControlView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BinYieldCardControl";
            this.Text = "BinYieldCardControl";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.BinYieldCardControl_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private Control.BinYieldCardControlView binYieldCardControlView1;
    }
}