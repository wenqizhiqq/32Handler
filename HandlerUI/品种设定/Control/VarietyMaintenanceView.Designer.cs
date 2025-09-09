namespace HandlerUI.品种设定.Control
{
    partial class VarietyMaintenanceView
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.listBox_VarietyNameList = new System.Windows.Forms.ListBox();
            this.textBox_VarietyName = new System.Windows.Forms.TextBox();
            this.button_New = new System.Windows.Forms.Button();
            this.button_Del = new System.Windows.Forms.Button();
            this.button_Copy = new System.Windows.Forms.Button();
            this.button_ResetName = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // listBox_VarietyNameList
            // 
            this.listBox_VarietyNameList.BackColor = System.Drawing.SystemColors.Menu;
            this.listBox_VarietyNameList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBox_VarietyNameList.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.listBox_VarietyNameList.Font = new System.Drawing.Font("宋体", 13F);
            this.listBox_VarietyNameList.FormattingEnabled = true;
            this.listBox_VarietyNameList.ItemHeight = 20;
            this.listBox_VarietyNameList.Items.AddRange(new object[] {
            "dnan jkn",
            "fkasfkm",
            "fkjasnjkf",
            "fkanmfkl",
            "fksdmg"});
            this.listBox_VarietyNameList.Location = new System.Drawing.Point(0, 40);
            this.listBox_VarietyNameList.Margin = new System.Windows.Forms.Padding(0);
            this.listBox_VarietyNameList.Name = "listBox_VarietyNameList";
            this.tableLayoutPanel1.SetRowSpan(this.listBox_VarietyNameList, 5);
            this.listBox_VarietyNameList.Size = new System.Drawing.Size(242, 406);
            this.listBox_VarietyNameList.TabIndex = 1;
            this.listBox_VarietyNameList.SelectedIndexChanged += new System.EventHandler(this.listBox_VarietyNameList_SelectedIndexChanged);
            // 
            // textBox_VarietyName
            // 
            this.textBox_VarietyName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tableLayoutPanel1.SetColumnSpan(this.textBox_VarietyName, 2);
            this.textBox_VarietyName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_VarietyName.Font = new System.Drawing.Font("宋体", 14F);
            this.textBox_VarietyName.Location = new System.Drawing.Point(0, 0);
            this.textBox_VarietyName.Margin = new System.Windows.Forms.Padding(0);
            this.textBox_VarietyName.Multiline = true;
            this.textBox_VarietyName.Name = "textBox_VarietyName";
            this.textBox_VarietyName.Size = new System.Drawing.Size(373, 40);
            this.textBox_VarietyName.TabIndex = 2;
            // 
            // button_New
            // 
            this.button_New.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button_New.Font = new System.Drawing.Font("宋体", 12F);
            this.button_New.Location = new System.Drawing.Point(245, 43);
            this.button_New.Name = "button_New";
            this.button_New.Size = new System.Drawing.Size(125, 39);
            this.button_New.TabIndex = 3;
            this.button_New.Tag = "新建";
            this.button_New.Text = "新建";
            this.button_New.UseVisualStyleBackColor = true;
            this.button_New.Click += new System.EventHandler(this.button_Click);
            // 
            // button_Del
            // 
            this.button_Del.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button_Del.Font = new System.Drawing.Font("宋体", 12F);
            this.button_Del.Location = new System.Drawing.Point(245, 88);
            this.button_Del.Name = "button_Del";
            this.button_Del.Size = new System.Drawing.Size(125, 39);
            this.button_Del.TabIndex = 4;
            this.button_Del.Tag = "删除";
            this.button_Del.Text = "删除";
            this.button_Del.UseVisualStyleBackColor = true;
            this.button_Del.Click += new System.EventHandler(this.button_Click);
            // 
            // button_Copy
            // 
            this.button_Copy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button_Copy.Font = new System.Drawing.Font("宋体", 12F);
            this.button_Copy.Location = new System.Drawing.Point(245, 133);
            this.button_Copy.Name = "button_Copy";
            this.button_Copy.Size = new System.Drawing.Size(125, 39);
            this.button_Copy.TabIndex = 5;
            this.button_Copy.Tag = "复制";
            this.button_Copy.Text = "复制";
            this.button_Copy.UseVisualStyleBackColor = true;
            this.button_Copy.Click += new System.EventHandler(this.button_Click);
            // 
            // button_ResetName
            // 
            this.button_ResetName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button_ResetName.Font = new System.Drawing.Font("宋体", 12F);
            this.button_ResetName.Location = new System.Drawing.Point(245, 178);
            this.button_ResetName.Name = "button_ResetName";
            this.button_ResetName.Size = new System.Drawing.Size(125, 39);
            this.button_ResetName.TabIndex = 6;
            this.button_ResetName.Tag = "重命名";
            this.button_ResetName.Text = "重命名";
            this.button_ResetName.UseVisualStyleBackColor = true;
            this.button_ResetName.Click += new System.EventHandler(this.button_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tableLayoutPanel1.Controls.Add(this.textBox_VarietyName, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.button_ResetName, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.button_Copy, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.button_New, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.button_Del, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.listBox_VarietyNameList, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 6;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55.55556F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(373, 446);
            this.tableLayoutPanel1.TabIndex = 7;
            // 
            // VarietyMaintenanceView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "VarietyMaintenanceView";
            this.Size = new System.Drawing.Size(373, 446);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ListBox listBox_VarietyNameList;
        private System.Windows.Forms.TextBox textBox_VarietyName;
        private System.Windows.Forms.Button button_New;
        private System.Windows.Forms.Button button_Del;
        private System.Windows.Forms.Button button_Copy;
        private System.Windows.Forms.Button button_ResetName;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}
