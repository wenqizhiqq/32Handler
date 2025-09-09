namespace HandlerUI.诊断.UI
{
    partial class Diagnosis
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Diagnosis));
            this.diagnosisView1 = new HandlerUI.诊断.Control.DiagnosisView();
            this.SuspendLayout();
            // 
            // diagnosisView1
            // 
            this.diagnosisView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.diagnosisView1.Location = new System.Drawing.Point(0, 0);
            this.diagnosisView1.Name = "diagnosisView1";
            this.diagnosisView1.Size = new System.Drawing.Size(1094, 623);
            this.diagnosisView1.TabIndex = 0;
            // 
            // Diagnosis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1094, 623);
            this.Controls.Add(this.diagnosisView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Diagnosis";
            this.Text = "诊断";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Diagnosis_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private Control.DiagnosisView diagnosisView1;
    }
}