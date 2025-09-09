namespace HandlerUI.品种设定.UI
{
    partial class TestClean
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TestClean));
            this.testCleanView1 = new HandlerUI.品种设定.Control.TestCleanView();
            this.SuspendLayout();
            // 
            // testCleanView1
            // 
            this.testCleanView1._ContactType = new string[] {
        "直接接触",
        "落料接触"};
            this.testCleanView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.testCleanView1.Location = new System.Drawing.Point(0, 0);
            this.testCleanView1.Name = "testCleanView1";
            this.testCleanView1.Size = new System.Drawing.Size(617, 527);
            this.testCleanView1.TabIndex = 0;
            // 
            // TestClean
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(617, 527);
            this.Controls.Add(this.testCleanView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TestClean";
            this.Text = "测试座清洁";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TestClean_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private Control.TestCleanView testCleanView1;
    }
}