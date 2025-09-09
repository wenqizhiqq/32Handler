namespace HandlerUI.品种设定.Control
{
    partial class TestInterfaceView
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdo_tcp = new System.Windows.Forms.RadioButton();
            this.rdo_rs232 = new System.Windows.Forms.RadioButton();
            this.rdo_gpib = new System.Windows.Forms.RadioButton();
            this.rdo_ttl = new System.Windows.Forms.RadioButton();
            this.chck_type = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cmb_address = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_connect = new System.Windows.Forms.TextBox();
            this.txt_tester_times = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.txt_alarm_times = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_H_开测延时 = new System.Windows.Forms.TextBox();
            this.comboBox3 = new System.Windows.Forms.ComboBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_apply = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdo_tcp);
            this.groupBox1.Controls.Add(this.rdo_rs232);
            this.groupBox1.Controls.Add(this.rdo_gpib);
            this.groupBox1.Controls.Add(this.rdo_ttl);
            this.groupBox1.Controls.Add(this.chck_type);
            this.groupBox1.Location = new System.Drawing.Point(8, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(469, 73);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Type";
            // 
            // rdo_tcp
            // 
            this.rdo_tcp.AutoSize = true;
            this.rdo_tcp.Location = new System.Drawing.Point(232, 34);
            this.rdo_tcp.Name = "rdo_tcp";
            this.rdo_tcp.Size = new System.Drawing.Size(49, 19);
            this.rdo_tcp.TabIndex = 4;
            this.rdo_tcp.Text = "TCP";
            this.rdo_tcp.UseVisualStyleBackColor = true;
            // 
            // rdo_rs232
            // 
            this.rdo_rs232.AutoSize = true;
            this.rdo_rs232.Location = new System.Drawing.Point(145, 34);
            this.rdo_rs232.Name = "rdo_rs232";
            this.rdo_rs232.Size = new System.Drawing.Size(65, 19);
            this.rdo_rs232.TabIndex = 3;
            this.rdo_rs232.Text = "RS232";
            this.rdo_rs232.UseVisualStyleBackColor = true;
            // 
            // rdo_gpib
            // 
            this.rdo_gpib.AutoSize = true;
            this.rdo_gpib.Checked = true;
            this.rdo_gpib.Location = new System.Drawing.Point(74, 34);
            this.rdo_gpib.Name = "rdo_gpib";
            this.rdo_gpib.Size = new System.Drawing.Size(57, 19);
            this.rdo_gpib.TabIndex = 2;
            this.rdo_gpib.TabStop = true;
            this.rdo_gpib.Text = "GPIB";
            this.rdo_gpib.UseVisualStyleBackColor = true;
            // 
            // rdo_ttl
            // 
            this.rdo_ttl.AutoSize = true;
            this.rdo_ttl.Location = new System.Drawing.Point(9, 34);
            this.rdo_ttl.Name = "rdo_ttl";
            this.rdo_ttl.Size = new System.Drawing.Size(49, 19);
            this.rdo_ttl.TabIndex = 1;
            this.rdo_ttl.Text = "TTL";
            this.rdo_ttl.UseVisualStyleBackColor = true;
            // 
            // chck_type
            // 
            this.chck_type.AutoSize = true;
            this.chck_type.Location = new System.Drawing.Point(101, 0);
            this.chck_type.Name = "chck_type";
            this.chck_type.Size = new System.Drawing.Size(143, 19);
            this.chck_type.TabIndex = 0;
            this.chck_type.Text = "不停机@BinError";
            this.chck_type.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cmb_address);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txt_connect);
            this.groupBox2.Controls.Add(this.txt_tester_times);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label23);
            this.groupBox2.Controls.Add(this.txt_alarm_times);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.txt_H_开测延时);
            this.groupBox2.Location = new System.Drawing.Point(6, 82);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(471, 129);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "GPIB测试";
            // 
            // cmb_address
            // 
            this.cmb_address.Font = new System.Drawing.Font("宋体", 12F);
            this.cmb_address.FormattingEnabled = true;
            this.cmb_address.Items.AddRange(new object[] {
            "0",
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23",
            "24",
            "25",
            "26",
            "27",
            "28",
            "29",
            "30"});
            this.cmb_address.Location = new System.Drawing.Point(87, 23);
            this.cmb_address.Name = "cmb_address";
            this.cmb_address.Size = new System.Drawing.Size(97, 24);
            this.cmb_address.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(37, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "地址";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_connect
            // 
            this.txt_connect.Font = new System.Drawing.Font("宋体", 12F);
            this.txt_connect.Location = new System.Drawing.Point(335, 19);
            this.txt_connect.Name = "txt_connect";
            this.txt_connect.Size = new System.Drawing.Size(100, 26);
            this.txt_connect.TabIndex = 8;
            this.txt_connect.Text = "10";
            this.txt_connect.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_connect_KeyPress);
            // 
            // txt_tester_times
            // 
            this.txt_tester_times.Font = new System.Drawing.Font("宋体", 12F);
            this.txt_tester_times.Location = new System.Drawing.Point(87, 53);
            this.txt_tester_times.Name = "txt_tester_times";
            this.txt_tester_times.Size = new System.Drawing.Size(100, 26);
            this.txt_tester_times.TabIndex = 8;
            this.txt_tester_times.Text = "500000";
            this.txt_tester_times.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_connect_KeyPress);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.label10.Location = new System.Drawing.Point(440, 56);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(25, 17);
            this.label10.TabIndex = 53;
            this.label10.Text = "ms";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.label6.Location = new System.Drawing.Point(192, 90);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(25, 17);
            this.label6.TabIndex = 53;
            this.label6.Text = "ms";
            // 
            // label9
            // 
            this.label9.Location = new System.Drawing.Point(257, 19);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(72, 23);
            this.label9.TabIndex = 6;
            this.label9.Text = "重连次数";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.label8.Location = new System.Drawing.Point(440, 25);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(25, 17);
            this.label8.TabIndex = 53;
            this.label8.Text = "ms";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(6, 53);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(72, 23);
            this.label4.TabIndex = 6;
            this.label4.Text = "超时时间";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(231, 51);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(98, 23);
            this.label7.TabIndex = 7;
            this.label7.Text = "报警超时时间";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.label23.Location = new System.Drawing.Point(192, 59);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(25, 17);
            this.label23.TabIndex = 53;
            this.label23.Text = "ms";
            // 
            // txt_alarm_times
            // 
            this.txt_alarm_times.Font = new System.Drawing.Font("宋体", 12F);
            this.txt_alarm_times.Location = new System.Drawing.Point(335, 51);
            this.txt_alarm_times.Name = "txt_alarm_times";
            this.txt_alarm_times.Size = new System.Drawing.Size(100, 26);
            this.txt_alarm_times.TabIndex = 9;
            this.txt_alarm_times.Text = "15000";
            this.txt_alarm_times.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_connect_KeyPress);
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(8, 85);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 23);
            this.label5.TabIndex = 7;
            this.label5.Text = "开测延时";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_H_开测延时
            // 
            this.txt_H_开测延时.Font = new System.Drawing.Font("宋体", 12F);
            this.txt_H_开测延时.Location = new System.Drawing.Point(87, 85);
            this.txt_H_开测延时.Name = "txt_H_开测延时";
            this.txt_H_开测延时.Size = new System.Drawing.Size(100, 26);
            this.txt_H_开测延时.TabIndex = 9;
            this.txt_H_开测延时.Text = "1";
            this.txt_H_开测延时.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_connect_KeyPress);
            // 
            // comboBox3
            // 
            this.comboBox3.Font = new System.Drawing.Font("宋体", 12F);
            this.comboBox3.FormattingEnabled = true;
            this.comboBox3.Items.AddRange(new object[] {
            "STD"});
            this.comboBox3.Location = new System.Drawing.Point(361, 323);
            this.comboBox3.Name = "comboBox3";
            this.comboBox3.Size = new System.Drawing.Size(29, 24);
            this.comboBox3.TabIndex = 5;
            this.comboBox3.Visible = false;
            // 
            // comboBox1
            // 
            this.comboBox1.Font = new System.Drawing.Font("宋体", 12F);
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "0",
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.comboBox1.Location = new System.Drawing.Point(140, 323);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(100, 24);
            this.comboBox1.TabIndex = 3;
            this.comboBox1.Visible = false;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(246, 321);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(109, 23);
            this.label3.TabIndex = 2;
            this.label3.Text = "ProtocoTypes";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label3.Visible = false;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(63, 323);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "BoardID";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label1.Visible = false;
            // 
            // btn_apply
            // 
            this.btn_apply.Font = new System.Drawing.Font("宋体", 12F);
            this.btn_apply.Location = new System.Drawing.Point(198, 222);
            this.btn_apply.Name = "btn_apply";
            this.btn_apply.Size = new System.Drawing.Size(100, 36);
            this.btn_apply.TabIndex = 10;
            this.btn_apply.Text = "应用";
            this.btn_apply.UseVisualStyleBackColor = true;
            // 
            // TestInterfaceView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBox3);
            this.Controls.Add(this.btn_apply);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("宋体", 11F);
            this.Name = "TestInterfaceView";
            this.Size = new System.Drawing.Size(483, 270);
            this.Load += new System.EventHandler(this.TestInterfaceView_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chck_type;
        private System.Windows.Forms.RadioButton rdo_tcp;
        private System.Windows.Forms.RadioButton rdo_rs232;
        private System.Windows.Forms.RadioButton rdo_gpib;
        private System.Windows.Forms.RadioButton rdo_ttl;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ComboBox comboBox3;
        private System.Windows.Forms.ComboBox cmb_address;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_tester_times;
        private System.Windows.Forms.TextBox txt_H_开测延时;
        private System.Windows.Forms.Button btn_apply;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt_connect;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txt_alarm_times;
    }
}
