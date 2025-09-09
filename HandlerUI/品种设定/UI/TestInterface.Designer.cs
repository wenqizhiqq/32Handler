namespace HandlerUI.品种设定.UI
{
    partial class TestInterface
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TestInterface));
            this.testInterfaceView2 = new HandlerUI.品种设定.Control.TestInterfaceView();
            this.SuspendLayout();
            // 
            // testInterfaceView2
            // 
            this.testInterfaceView2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.testInterfaceView2.Font = new System.Drawing.Font("宋体", 11F);
            this.testInterfaceView2.Location = new System.Drawing.Point(0, 0);
            this.testInterfaceView2.Name = "testInterfaceView2";
            this.testInterfaceView2.Size = new System.Drawing.Size(484, 269);
            this.testInterfaceView2.TabIndex = 0;
            // 
            // TestInterface
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 269);
            this.Controls.Add(this.testInterfaceView2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TestInterface";
            this.Text = "测试接口设定";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TestInterface_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private Control.TestInterfaceView testInterfaceView1;
        private Control.TestInterfaceView testInterfaceView2;
    }
}