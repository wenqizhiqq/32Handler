namespace HandlerUI.品种设定.UI
{
    partial class VarietyMaintenance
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
            this.varietyMaintenanceView1 = new HandlerUI.品种设定.Control.VarietyMaintenanceView();
            this.SuspendLayout();
            // 
            // varietyMaintenanceView1
            // 
            this.varietyMaintenanceView1._CurSelVarietyName = "";
            this.varietyMaintenanceView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.varietyMaintenanceView1.Location = new System.Drawing.Point(0, 0);
            this.varietyMaintenanceView1.Name = "varietyMaintenanceView1";
            this.varietyMaintenanceView1.Size = new System.Drawing.Size(294, 332);
            this.varietyMaintenanceView1.TabIndex = 0;
            // 
            // VarietyMaintenance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(294, 332);
            this.Controls.Add(this.varietyMaintenanceView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "VarietyMaintenance";
            this.Text = "VarietyMaintenance";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.VarietyMaintenance_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        public Control.VarietyMaintenanceView varietyMaintenanceView1;
    }
}