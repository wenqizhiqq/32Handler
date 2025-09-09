namespace HandlerUI.设定模式.UI
{
    partial class ModeSetting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ModeSetting));
            this.modeSettingView1 = new HandlerUI.设定模式.Control.ModeSettingView();
            this.SuspendLayout();
            // 
            // modeSettingView1
            // 
            this.modeSettingView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.modeSettingView1.Location = new System.Drawing.Point(0, 0);
            this.modeSettingView1.Name = "modeSettingView1";
            this.modeSettingView1.Size = new System.Drawing.Size(246, 255);
            this.modeSettingView1.TabIndex = 0;
            // 
            // ModeSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(246, 255);
            this.Controls.Add(this.modeSettingView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ModeSetting";
            this.Text = "工作模式设定";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ModeSetting_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private Control.ModeSettingView modeSettingView1;
    }
}