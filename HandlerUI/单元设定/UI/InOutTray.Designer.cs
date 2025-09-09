namespace HandlerUI.单元设定.UI
{
    partial class InOutTray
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InOutTray));
            this.inOutTrayView1 = new HandlerUI.单元设定.Control.InOutTrayView();
            this.SuspendLayout();
            // 
            // inOutTrayView1
            // 
            this.inOutTrayView1._ChangeTrayType = new string[] {
        "Manual",
        "Auto"};
            this.inOutTrayView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inOutTrayView1.Location = new System.Drawing.Point(0, 0);
            this.inOutTrayView1.Name = "inOutTrayView1";
            this.inOutTrayView1.Size = new System.Drawing.Size(523, 369);
            this.inOutTrayView1.TabIndex = 0;
            // 
            // InOutTray
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(523, 369);
            this.Controls.Add(this.inOutTrayView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "InOutTray";
            this.Text = "进出盘设定";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.InOutTray_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private Control.InOutTrayView inOutTrayView1;
    }
}