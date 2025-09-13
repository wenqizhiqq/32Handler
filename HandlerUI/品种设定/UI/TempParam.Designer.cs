namespace HandlerUI.品种设定.UI
{
    partial class TempParam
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TempParam));
            this.tempParamView1 = new HandlerUI.品种设定.Control.TempParamView();
            this.SuspendLayout();
            // 
            // tempParamView1
            // 
            this.tempParamView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tempParamView1.Location = new System.Drawing.Point(0, 0);
            this.tempParamView1.Name = "tempParamView1";
            this.tempParamView1.Size = new System.Drawing.Size(993, 683);
            this.tempParamView1.TabIndex = 0;
            // 
            // TempParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(993, 683);
            this.Controls.Add(this.tempParamView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TempParam";
            this.Text = "温度参数设定";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TempParam_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private Control.TempParamView tempParamView1;
    }
}