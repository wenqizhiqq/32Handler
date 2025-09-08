namespace HandlerUI.品种设定.UI
{
    partial class BinSetting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BinSetting));
            this.binSettingView1 = new HandlerUI.品种设定.Control.BinSettingView();
            this.SuspendLayout();
            // 
            // binSettingView1
            // 
            this.binSettingView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.binSettingView1.Location = new System.Drawing.Point(0, 0);
            this.binSettingView1.Name = "binSettingView1";
            this.binSettingView1.Size = new System.Drawing.Size(965, 597);
            this.binSettingView1.TabIndex = 0;
            // 
            // BinSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(965, 597);
            this.Controls.Add(this.binSettingView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BinSetting";
            this.Text = "Bin分类设定";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.BinSetting_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private Control.BinSettingView binSettingView1;
    }
}