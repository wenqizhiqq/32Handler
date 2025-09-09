namespace HandlerUI.单元设定.UI
{
    partial class TestArmSet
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TestArmSet));
            this.testArmSetView1 = new HandlerUI.单元设定.Control.TestArmSetView();
            this.SuspendLayout();
            // 
            // testArmSetView1
            // 
            this.testArmSetView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.testArmSetView1.Location = new System.Drawing.Point(0, 0);
            this.testArmSetView1.Name = "testArmSetView1";
            this.testArmSetView1.Size = new System.Drawing.Size(568, 304);
            this.testArmSetView1.TabIndex = 0;
            // 
            // TestArmSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(568, 304);
            this.Controls.Add(this.testArmSetView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TestArmSet";
            this.Text = "测试臂设定";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TestArmSet_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private Control.TestArmSetView testArmSetView1;
    }
}