namespace HandlerUI.品种设定.UI
{
    partial class TrayDefinition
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TrayDefinition));
            this.trayDefinitionView1 = new HandlerUI.品种设定.Control.TrayDefinitionView();
            this.SuspendLayout();
            // 
            // trayDefinitionView1
            // 
            this.trayDefinitionView1._RotationType = new string[] {
        "Rot90",
        "Rotm90",
        "Rot180"};
            this.trayDefinitionView1._TakeType = new string[] {
        "Optimal",
        "Row",
        "One"};
            this.trayDefinitionView1._TrayType = new string[] {
        "Type1",
        "Type2",
        "Type3"};
            this.trayDefinitionView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trayDefinitionView1.Location = new System.Drawing.Point(0, 0);
            this.trayDefinitionView1.Name = "trayDefinitionView1";
            this.trayDefinitionView1.Size = new System.Drawing.Size(709, 471);
            this.trayDefinitionView1.TabIndex = 0;
            // 
            // TrayDefinition
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(709, 471);
            this.Controls.Add(this.trayDefinitionView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TrayDefinition";
            this.Text = "料盘设定";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TrayDefinition_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private Control.TrayDefinitionView trayDefinitionView1;
    }
}