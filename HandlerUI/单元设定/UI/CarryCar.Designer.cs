namespace HandlerUI.单元设定.UI
{
    partial class CarryCar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CarryCar));
            this.carryCarView1 = new HandlerUI.单元设定.Control.CarryCarView();
            this.SuspendLayout();
            // 
            // carryCarView1
            // 
            this.carryCarView1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.carryCarView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carryCarView1.Location = new System.Drawing.Point(0, 0);
            this.carryCarView1.Name = "carryCarView1";
            this.carryCarView1.Size = new System.Drawing.Size(374, 177);
            this.carryCarView1.TabIndex = 0;
            // 
            // CarryCar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(374, 177);
            this.Controls.Add(this.carryCarView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CarryCar";
            this.Text = "运料小车设定";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CarryCar_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private Control.CarryCarView carryCarView1;
    }
}