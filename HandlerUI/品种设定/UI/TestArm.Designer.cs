using System;
using System.Windows.Forms;

namespace HandlerUI.品种设定.UI
{
    partial class TestArm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TestArm));
            this.testArmView1 = new HandlerUI.品种设定.Control.TestArmView();
            this.SuspendLayout();
            // 
            // testArmView1
            // 
            this.testArmView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.testArmView1.Location = new System.Drawing.Point(0, 0);
            this.testArmView1.Name = "testArmView1";
            this.testArmView1.Size = new System.Drawing.Size(729, 728);
            this.testArmView1.TabIndex = 0;
            // 
            // TestArm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(729, 728);
            this.Controls.Add(this.testArmView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TestArm";
            this.Text = "测试臂(取放设定)";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TestArm_FormClosing);
            this.ResumeLayout(false);

        }
      

        #endregion

        private Control.TestArmView testArmView1;
    }
}