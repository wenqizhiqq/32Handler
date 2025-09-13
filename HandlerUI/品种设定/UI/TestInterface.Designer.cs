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
            this.testInterfaceView1 = new HandlerUI.品种设定.Control.TestInterfaceView();
            this.SuspendLayout();
            // 
            // testInterfaceView1
            // 
            this.testInterfaceView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.testInterfaceView1.Location = new System.Drawing.Point(0, 0);
            this.testInterfaceView1.Name = "testInterfaceView1";
            this.testInterfaceView1.Size = new System.Drawing.Size(286, 330);
            this.testInterfaceView1.TabIndex = 0;
            // 
            // TestInterface
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(286, 330);
            this.Controls.Add(this.testInterfaceView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TestInterface";
            this.Text = "TestInterface";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TestInterface_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private Control.TestInterfaceView testInterfaceView1;
    }
}