namespace HandlerUI.维护配置.UI
{
    partial class SafetySettings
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
            this.safetySettingsView1 = new HandlerUI.维护配置.Control.SafetySettingsView();
            this.SuspendLayout();
            // 
            // safetySettingsView1
            // 
            this.safetySettingsView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.safetySettingsView1.Location = new System.Drawing.Point(0, 0);
            this.safetySettingsView1.Name = "safetySettingsView1";
            this.safetySettingsView1.Size = new System.Drawing.Size(372, 172);
            this.safetySettingsView1.TabIndex = 0;
            // 
            // SafetySettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(372, 172);
            this.Controls.Add(this.safetySettingsView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SafetySettings";
            this.Text = "SafetySettings";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SafetySettings_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private Control.SafetySettingsView safetySettingsView1;
    }
}