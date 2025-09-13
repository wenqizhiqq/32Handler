namespace HandlerUI.温度设定.UI
{
    partial class TempSetting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TempSetting));
            this.tempSettingView1 = new HandlerUI.温度设定.Control.TempSettingView();
            this.SuspendLayout();
            // 
            // tempSettingView1
            // 
            this.tempSettingView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tempSettingView1.Location = new System.Drawing.Point(0, 0);
            this.tempSettingView1.Name = "tempSettingView1";
            this.tempSettingView1.Size = new System.Drawing.Size(137, 121);
            this.tempSettingView1.TabIndex = 0;
            // 
            // TempSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(137, 121);
            this.Controls.Add(this.tempSettingView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TempSetting";
            this.Text = "温控模式";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TempSetting_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private HandlerUI.温度设定.Control.TempSettingView tempSettingView1;
    }
}