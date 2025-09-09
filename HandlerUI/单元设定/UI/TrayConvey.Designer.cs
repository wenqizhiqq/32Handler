namespace HandlerUI.单元设定.UI
{
    partial class TrayConvey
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TrayConvey));
            this.trayConveyView1 = new HandlerUI.单元设定.Control.TrayConveyView();
            this.SuspendLayout();
            // 
            // trayConveyView1
            // 
            this.trayConveyView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trayConveyView1.Location = new System.Drawing.Point(0, 0);
            this.trayConveyView1.Name = "trayConveyView1";
            this.trayConveyView1.Size = new System.Drawing.Size(370, 188);
            this.trayConveyView1.TabIndex = 0;
            // 
            // TrayConvey
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(370, 188);
            this.Controls.Add(this.trayConveyView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TrayConvey";
            this.Text = "料盘搬运臂设定";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TrayConvey_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private Control.TrayConveyView trayConveyView1;
    }
}