namespace HandlerUI.单元设定.UI
{
    partial class LoadULoadArm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoadULoadArm));
            this.loadULoadArmView1 = new HandlerUI.单元设定.Control.LoadULoadArmView();
            this.SuspendLayout();
            // 
            // loadULoadArmView1
            // 
            this.loadULoadArmView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loadULoadArmView1.Location = new System.Drawing.Point(0, 0);
            this.loadULoadArmView1.Name = "loadULoadArmView1";
            this.loadULoadArmView1.Size = new System.Drawing.Size(557, 395);
            this.loadULoadArmView1.TabIndex = 0;
            // 
            // LoadULoadArm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(557, 395);
            this.Controls.Add(this.loadULoadArmView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoadULoadArm";
            this.Text = "上下料臂设定";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.LoadULoadArm_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private Control.LoadULoadArmView loadULoadArmView1;
    }
}