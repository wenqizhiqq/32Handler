namespace HandlerUI.品种设定.Control
{
    partial class TestModeView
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
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.panel_Image = new System.Windows.Forms.Panel();
            this.mainPictureBox = new System.Windows.Forms.PictureBox();
            this.label_Yoffset = new System.Windows.Forms.Label();
            this.textBox_Yoffset = new System.Windows.Forms.TextBox();
            this.textBox_Xoffset = new System.Windows.Forms.TextBox();
            this.label_Xoffset = new System.Windows.Forms.Label();
            this.checkBox_AirChanged = new System.Windows.Forms.CheckBox();
            this.groupBox_CarType = new System.Windows.Forms.GroupBox();
            this.label_CurCheckCarType = new System.Windows.Forms.Label();
            this.groupBox_TestNum = new System.Windows.Forms.GroupBox();
            this.groupBox_CarryCar = new System.Windows.Forms.GroupBox();
            this.radioButton_OnlyUseB = new System.Windows.Forms.RadioButton();
            this.radioButton_OnlyUseA = new System.Windows.Forms.RadioButton();
            this.radioButton_UseTwoCar = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox_time = new System.Windows.Forms.TextBox();
            this.label_time = new System.Windows.Forms.Label();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.label_Logic = new System.Windows.Forms.Label();
            this.checkBox_S4 = new System.Windows.Forms.CheckBox();
            this.checkBox_S3 = new System.Windows.Forms.CheckBox();
            this.checkBox_S2 = new System.Windows.Forms.CheckBox();
            this.checkBox_S1 = new System.Windows.Forms.CheckBox();
            this.label_CylinderNum = new System.Windows.Forms.Label();
            this.textBox_CylinderNum = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.checkBox8 = new System.Windows.Forms.CheckBox();
            this.checkBox7 = new System.Windows.Forms.CheckBox();
            this.checkBox6 = new System.Windows.Forms.CheckBox();
            this.checkBox5 = new System.Windows.Forms.CheckBox();
            this.checkBox4 = new System.Windows.Forms.CheckBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.button_OK = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.panel_Image.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mainPictureBox)).BeginInit();
            this.groupBox_CarType.SuspendLayout();
            this.groupBox_TestNum.SuspendLayout();
            this.groupBox_CarryCar.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView
            // 
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.Location = new System.Drawing.Point(3, 20);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.RowTemplate.Height = 23;
            this.dataGridView.Size = new System.Drawing.Size(693, 216);
            this.dataGridView.TabIndex = 0;
            this.dataGridView.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dataGridView_CellBeginEdit);
            this.dataGridView.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellValueChanged);
            // 
            // panel_Image
            // 
            this.panel_Image.BackColor = System.Drawing.Color.White;
            this.panel_Image.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel_Image.Controls.Add(this.mainPictureBox);
            this.panel_Image.Location = new System.Drawing.Point(122, 32);
            this.panel_Image.Name = "panel_Image";
            this.panel_Image.Size = new System.Drawing.Size(384, 144);
            this.panel_Image.TabIndex = 1;
            this.panel_Image.MouseWheel += Panel_Image_MouseWheel;

            // 
            // mainPictureBox
            // 
            this.mainPictureBox.BackColor = System.Drawing.Color.White;
            this.mainPictureBox.Location = new System.Drawing.Point(8, 8);
            this.mainPictureBox.Margin = new System.Windows.Forms.Padding(3, 10, 3, 10);
            this.mainPictureBox.Name = "mainPictureBox";
            this.mainPictureBox.Padding = new System.Windows.Forms.Padding(0, 100, 0, 100);
            this.mainPictureBox.Size = new System.Drawing.Size(366, 124);
            this.mainPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.mainPictureBox.TabIndex = 0;
            this.mainPictureBox.TabStop = false;
            // 
            // label_Yoffset
            // 
            this.label_Yoffset.Font = new System.Drawing.Font("宋体", 11F);
            this.label_Yoffset.Location = new System.Drawing.Point(27, 62);
            this.label_Yoffset.Name = "label_Yoffset";
            this.label_Yoffset.Size = new System.Drawing.Size(77, 23);
            this.label_Yoffset.TabIndex = 2;
            this.label_Yoffset.Text = "间距Y(mm)";
            this.label_Yoffset.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox_Yoffset
            // 
            this.textBox_Yoffset.Font = new System.Drawing.Font("宋体", 12F);
            this.textBox_Yoffset.Location = new System.Drawing.Point(16, 90);
            this.textBox_Yoffset.Name = "textBox_Yoffset";
            this.textBox_Yoffset.Size = new System.Drawing.Size(100, 26);
            this.textBox_Yoffset.TabIndex = 3;
            this.textBox_Yoffset.Tag = "_ColOffset";
            this.textBox_Yoffset.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_Xoffset_KeyPress);
            // 
            // textBox_Xoffset
            // 
            this.textBox_Xoffset.Font = new System.Drawing.Font("宋体", 12F);
            this.textBox_Xoffset.Location = new System.Drawing.Point(222, 180);
            this.textBox_Xoffset.Name = "textBox_Xoffset";
            this.textBox_Xoffset.Size = new System.Drawing.Size(100, 26);
            this.textBox_Xoffset.TabIndex = 5;
            this.textBox_Xoffset.Tag = "_RowOffset";
            this.textBox_Xoffset.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_Xoffset_KeyPress);
            // 
            // label_Xoffset
            // 
            this.label_Xoffset.Location = new System.Drawing.Point(151, 183);
            this.label_Xoffset.Name = "label_Xoffset";
            this.label_Xoffset.Size = new System.Drawing.Size(65, 21);
            this.label_Xoffset.TabIndex = 4;
            this.label_Xoffset.Text = "间距X(mm)";
            this.label_Xoffset.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // checkBox_AirChanged
            // 
            this.checkBox_AirChanged.AutoSize = true;
            this.checkBox_AirChanged.Font = new System.Drawing.Font("宋体", 11F);
            this.checkBox_AirChanged.Location = new System.Drawing.Point(344, 183);
            this.checkBox_AirChanged.Name = "checkBox_AirChanged";
            this.checkBox_AirChanged.Size = new System.Drawing.Size(116, 19);
            this.checkBox_AirChanged.TabIndex = 6;
            this.checkBox_AirChanged.Text = "真空气路更改";
            this.checkBox_AirChanged.UseVisualStyleBackColor = true;
            // 
            // groupBox_CarType
            // 
            this.groupBox_CarType.Controls.Add(this.label_CurCheckCarType);
            this.groupBox_CarType.Controls.Add(this.textBox_Yoffset);
            this.groupBox_CarType.Controls.Add(this.checkBox_AirChanged);
            this.groupBox_CarType.Controls.Add(this.label_Yoffset);
            this.groupBox_CarType.Controls.Add(this.textBox_Xoffset);
            this.groupBox_CarType.Controls.Add(this.label2);
            this.groupBox_CarType.Controls.Add(this.label_Xoffset);
            this.groupBox_CarType.Controls.Add(this.panel_Image);
            this.groupBox_CarType.Location = new System.Drawing.Point(4, 2);
            this.groupBox_CarType.Name = "groupBox_CarType";
            this.groupBox_CarType.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.groupBox_CarType.Size = new System.Drawing.Size(699, 243);
            this.groupBox_CarType.TabIndex = 7;
            this.groupBox_CarType.TabStop = false;
            // 
            // label_CurCheckCarType
            // 
            this.label_CurCheckCarType.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.label_CurCheckCarType.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_CurCheckCarType.Location = new System.Drawing.Point(122, 3);
            this.label_CurCheckCarType.Name = "label_CurCheckCarType";
            this.label_CurCheckCarType.Size = new System.Drawing.Size(358, 23);
            this.label_CurCheckCarType.TabIndex = 7;
            this.label_CurCheckCarType.Text = "ThirtyTwo-Sites_R";
            this.label_CurCheckCarType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox_TestNum
            // 
            this.groupBox_TestNum.Controls.Add(this.dataGridView);
            this.groupBox_TestNum.Font = new System.Drawing.Font("宋体", 11F);
            this.groupBox_TestNum.Location = new System.Drawing.Point(4, 251);
            this.groupBox_TestNum.Name = "groupBox_TestNum";
            this.groupBox_TestNum.Size = new System.Drawing.Size(699, 239);
            this.groupBox_TestNum.TabIndex = 8;
            this.groupBox_TestNum.TabStop = false;
            this.groupBox_TestNum.Text = "测试通道映射";
            // 
            // groupBox_CarryCar
            // 
            this.groupBox_CarryCar.Controls.Add(this.radioButton_OnlyUseB);
            this.groupBox_CarryCar.Controls.Add(this.radioButton_OnlyUseA);
            this.groupBox_CarryCar.Controls.Add(this.radioButton_UseTwoCar);
            this.groupBox_CarryCar.Font = new System.Drawing.Font("宋体", 11F);
            this.groupBox_CarryCar.Location = new System.Drawing.Point(709, 2);
            this.groupBox_CarryCar.Name = "groupBox_CarryCar";
            this.groupBox_CarryCar.Size = new System.Drawing.Size(229, 98);
            this.groupBox_CarryCar.TabIndex = 9;
            this.groupBox_CarryCar.TabStop = false;
            this.groupBox_CarryCar.Text = "运料小车";
            // 
            // radioButton_OnlyUseB
            // 
            this.radioButton_OnlyUseB.AutoSize = true;
            this.radioButton_OnlyUseB.Location = new System.Drawing.Point(6, 68);
            this.radioButton_OnlyUseB.Name = "radioButton_OnlyUseB";
            this.radioButton_OnlyUseB.Size = new System.Drawing.Size(162, 19);
            this.radioButton_OnlyUseB.TabIndex = 2;
            this.radioButton_OnlyUseB.TabStop = true;
            this.radioButton_OnlyUseB.Text = "小车B(只使用小车B)";
            this.radioButton_OnlyUseB.UseVisualStyleBackColor = true;
            // 
            // radioButton_OnlyUseA
            // 
            this.radioButton_OnlyUseA.AutoSize = true;
            this.radioButton_OnlyUseA.Location = new System.Drawing.Point(6, 44);
            this.radioButton_OnlyUseA.Name = "radioButton_OnlyUseA";
            this.radioButton_OnlyUseA.Size = new System.Drawing.Size(162, 19);
            this.radioButton_OnlyUseA.TabIndex = 1;
            this.radioButton_OnlyUseA.TabStop = true;
            this.radioButton_OnlyUseA.Text = "小车A(只使用小车A)";
            this.radioButton_OnlyUseA.UseVisualStyleBackColor = true;
            // 
            // radioButton_UseTwoCar
            // 
            this.radioButton_UseTwoCar.AutoSize = true;
            this.radioButton_UseTwoCar.Location = new System.Drawing.Point(6, 20);
            this.radioButton_UseTwoCar.Name = "radioButton_UseTwoCar";
            this.radioButton_UseTwoCar.Size = new System.Drawing.Size(191, 19);
            this.radioButton_UseTwoCar.TabIndex = 0;
            this.radioButton_UseTwoCar.TabStop = true;
            this.radioButton_UseTwoCar.Text = "正常模式(使用两个小车)";
            this.radioButton_UseTwoCar.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.textBox_time);
            this.groupBox1.Controls.Add(this.label_time);
            this.groupBox1.Controls.Add(this.radioButton2);
            this.groupBox1.Controls.Add(this.radioButton1);
            this.groupBox1.Controls.Add(this.label_Logic);
            this.groupBox1.Controls.Add(this.checkBox_S4);
            this.groupBox1.Controls.Add(this.checkBox_S3);
            this.groupBox1.Controls.Add(this.checkBox_S2);
            this.groupBox1.Controls.Add(this.checkBox_S1);
            this.groupBox1.Font = new System.Drawing.Font("宋体", 11F);
            this.groupBox1.Location = new System.Drawing.Point(709, 104);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(229, 106);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "测试位检查";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(178, 77);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 15);
            this.label1.TabIndex = 9;
            this.label1.Text = "ms";
            // 
            // textBox_time
            // 
            this.textBox_time.Font = new System.Drawing.Font("宋体", 12F);
            this.textBox_time.Location = new System.Drawing.Point(74, 73);
            this.textBox_time.Name = "textBox_time";
            this.textBox_time.Size = new System.Drawing.Size(100, 26);
            this.textBox_time.TabIndex = 8;
            this.textBox_time.Tag = "_测试位检查_time";
            this.textBox_time.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_Xoffset_KeyPress);
            // 
            // label_time
            // 
            this.label_time.AutoSize = true;
            this.label_time.Location = new System.Drawing.Point(32, 78);
            this.label_time.Name = "label_time";
            this.label_time.Size = new System.Drawing.Size(37, 15);
            this.label_time.TabIndex = 7;
            this.label_time.Text = "时间";
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(114, 43);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(70, 19);
            this.radioButton2.TabIndex = 6;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "低电频";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(49, 44);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(70, 19);
            this.radioButton1.TabIndex = 5;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "高电频";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // label_Logic
            // 
            this.label_Logic.AutoSize = true;
            this.label_Logic.Location = new System.Drawing.Point(7, 44);
            this.label_Logic.Name = "label_Logic";
            this.label_Logic.Size = new System.Drawing.Size(37, 15);
            this.label_Logic.TabIndex = 4;
            this.label_Logic.Text = "逻辑";
            // 
            // checkBox_S4
            // 
            this.checkBox_S4.AutoSize = true;
            this.checkBox_S4.Location = new System.Drawing.Point(157, 21);
            this.checkBox_S4.Name = "checkBox_S4";
            this.checkBox_S4.Size = new System.Drawing.Size(42, 19);
            this.checkBox_S4.TabIndex = 3;
            this.checkBox_S4.Tag = "_测试位检查3";
            this.checkBox_S4.Text = "S4";
            this.checkBox_S4.UseVisualStyleBackColor = true;
            // 
            // checkBox_S3
            // 
            this.checkBox_S3.AutoSize = true;
            this.checkBox_S3.Location = new System.Drawing.Point(104, 21);
            this.checkBox_S3.Name = "checkBox_S3";
            this.checkBox_S3.Size = new System.Drawing.Size(42, 19);
            this.checkBox_S3.TabIndex = 2;
            this.checkBox_S3.Tag = "_测试位检查2";
            this.checkBox_S3.Text = "S3";
            this.checkBox_S3.UseVisualStyleBackColor = true;
            // 
            // checkBox_S2
            // 
            this.checkBox_S2.AutoSize = true;
            this.checkBox_S2.Location = new System.Drawing.Point(55, 20);
            this.checkBox_S2.Name = "checkBox_S2";
            this.checkBox_S2.Size = new System.Drawing.Size(42, 19);
            this.checkBox_S2.TabIndex = 1;
            this.checkBox_S2.Tag = "_测试位检查1";
            this.checkBox_S2.Text = "S2";
            this.checkBox_S2.UseVisualStyleBackColor = true;
            // 
            // checkBox_S1
            // 
            this.checkBox_S1.AutoSize = true;
            this.checkBox_S1.Location = new System.Drawing.Point(7, 21);
            this.checkBox_S1.Name = "checkBox_S1";
            this.checkBox_S1.Size = new System.Drawing.Size(42, 19);
            this.checkBox_S1.TabIndex = 0;
            this.checkBox_S1.Tag = "_测试位检查0";
            this.checkBox_S1.Text = "S1";
            this.checkBox_S1.UseVisualStyleBackColor = true;
            // 
            // label_CylinderNum
            // 
            this.label_CylinderNum.AutoSize = true;
            this.label_CylinderNum.Font = new System.Drawing.Font("宋体", 11F);
            this.label_CylinderNum.Location = new System.Drawing.Point(710, 221);
            this.label_CylinderNum.Name = "label_CylinderNum";
            this.label_CylinderNum.Size = new System.Drawing.Size(67, 15);
            this.label_CylinderNum.TabIndex = 11;
            this.label_CylinderNum.Text = "气缸数量";
            // 
            // textBox_CylinderNum
            // 
            this.textBox_CylinderNum.Font = new System.Drawing.Font("宋体", 12F);
            this.textBox_CylinderNum.Location = new System.Drawing.Point(783, 216);
            this.textBox_CylinderNum.Name = "textBox_CylinderNum";
            this.textBox_CylinderNum.Size = new System.Drawing.Size(100, 26);
            this.textBox_CylinderNum.TabIndex = 12;
            this.textBox_CylinderNum.Tag = "_测试位检查_SensorNum";
            this.textBox_CylinderNum.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_Xoffset_KeyPress);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.checkBox8);
            this.groupBox2.Controls.Add(this.checkBox7);
            this.groupBox2.Controls.Add(this.checkBox6);
            this.groupBox2.Controls.Add(this.checkBox5);
            this.groupBox2.Controls.Add(this.checkBox4);
            this.groupBox2.Controls.Add(this.checkBox3);
            this.groupBox2.Controls.Add(this.checkBox2);
            this.groupBox2.Controls.Add(this.checkBox1);
            this.groupBox2.Font = new System.Drawing.Font("宋体", 11F);
            this.groupBox2.Location = new System.Drawing.Point(708, 260);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(230, 58);
            this.groupBox2.TabIndex = 13;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "浮动检查传感器";
            // 
            // checkBox8
            // 
            this.checkBox8.AutoSize = true;
            this.checkBox8.CheckAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.checkBox8.Location = new System.Drawing.Point(193, 20);
            this.checkBox8.Name = "checkBox8";
            this.checkBox8.Size = new System.Drawing.Size(27, 33);
            this.checkBox8.TabIndex = 7;
            this.checkBox8.Tag = "_浮动检查传感器7";
            this.checkBox8.Text = "S7";
            this.checkBox8.UseVisualStyleBackColor = true;
            // 
            // checkBox7
            // 
            this.checkBox7.AutoSize = true;
            this.checkBox7.CheckAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.checkBox7.Location = new System.Drawing.Point(166, 20);
            this.checkBox7.Name = "checkBox7";
            this.checkBox7.Size = new System.Drawing.Size(27, 33);
            this.checkBox7.TabIndex = 6;
            this.checkBox7.Tag = "_浮动检查传感器6";
            this.checkBox7.Text = "S6";
            this.checkBox7.UseVisualStyleBackColor = true;
            // 
            // checkBox6
            // 
            this.checkBox6.AutoSize = true;
            this.checkBox6.CheckAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.checkBox6.Location = new System.Drawing.Point(139, 20);
            this.checkBox6.Name = "checkBox6";
            this.checkBox6.Size = new System.Drawing.Size(27, 33);
            this.checkBox6.TabIndex = 5;
            this.checkBox6.Tag = "_浮动检查传感器5";
            this.checkBox6.Text = "S5";
            this.checkBox6.UseVisualStyleBackColor = true;
            // 
            // checkBox5
            // 
            this.checkBox5.AutoSize = true;
            this.checkBox5.CheckAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.checkBox5.Location = new System.Drawing.Point(112, 20);
            this.checkBox5.Name = "checkBox5";
            this.checkBox5.Size = new System.Drawing.Size(27, 33);
            this.checkBox5.TabIndex = 4;
            this.checkBox5.Tag = "_浮动检查传感器4";
            this.checkBox5.Text = "S4";
            this.checkBox5.UseVisualStyleBackColor = true;
            // 
            // checkBox4
            // 
            this.checkBox4.AutoSize = true;
            this.checkBox4.CheckAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.checkBox4.Location = new System.Drawing.Point(85, 20);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new System.Drawing.Size(27, 33);
            this.checkBox4.TabIndex = 3;
            this.checkBox4.Tag = "_浮动检查传感器3";
            this.checkBox4.Text = "S3";
            this.checkBox4.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.CheckAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.checkBox3.Location = new System.Drawing.Point(58, 20);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(27, 33);
            this.checkBox3.TabIndex = 2;
            this.checkBox3.Tag = "_浮动检查传感器2";
            this.checkBox3.Text = "S2";
            this.checkBox3.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.CheckAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.checkBox2.Location = new System.Drawing.Point(31, 20);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(27, 33);
            this.checkBox2.TabIndex = 1;
            this.checkBox2.Tag = "_浮动检查传感器1";
            this.checkBox2.Text = "S1";
            this.checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.CheckAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.checkBox1.Location = new System.Drawing.Point(4, 20);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(27, 33);
            this.checkBox1.TabIndex = 0;
            this.checkBox1.Tag = "_浮动检查传感器0";
            this.checkBox1.Text = "S0";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // button_OK
            // 
            this.button_OK.Location = new System.Drawing.Point(774, 393);
            this.button_OK.Name = "button_OK";
            this.button_OK.Size = new System.Drawing.Size(100, 36);
            this.button_OK.TabIndex = 14;
            this.button_OK.Text = "应用";
            this.button_OK.UseVisualStyleBackColor = true;
            this.button_OK.Click += new System.EventHandler(this.button_OK_Click);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("宋体", 11F);
            this.label2.Location = new System.Drawing.Point(120, 212);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(238, 21);
            this.label2.TabIndex = 4;
            this.label2.Text = "x:[8,40,25,0,1];y:[2,42.5,39.105,0,1]";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TestModeView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.button_OK);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.textBox_CylinderNum);
            this.Controls.Add(this.label_CylinderNum);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox_CarryCar);
            this.Controls.Add(this.groupBox_TestNum);
            this.Controls.Add(this.groupBox_CarType);
            this.Name = "TestModeView";
            this.Size = new System.Drawing.Size(946, 498);
            this.Load += new System.EventHandler(this.TestModeView_Load);
            this.VisibleChanged += new System.EventHandler(this.TestModeView_VisibleChanged);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.panel_Image.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mainPictureBox)).EndInit();
            this.groupBox_CarType.ResumeLayout(false);
            this.groupBox_CarType.PerformLayout();
            this.groupBox_TestNum.ResumeLayout(false);
            this.groupBox_CarryCar.ResumeLayout(false);
            this.groupBox_CarryCar.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.Panel panel_Image;
        private System.Windows.Forms.PictureBox mainPictureBox;
        private System.Windows.Forms.Label label_Yoffset;
        private System.Windows.Forms.TextBox textBox_Yoffset;
        private System.Windows.Forms.TextBox textBox_Xoffset;
        private System.Windows.Forms.Label label_Xoffset;
        private System.Windows.Forms.CheckBox checkBox_AirChanged;
        private System.Windows.Forms.GroupBox groupBox_CarType;
        private System.Windows.Forms.Label label_CurCheckCarType;
        private System.Windows.Forms.GroupBox groupBox_TestNum;
        private System.Windows.Forms.GroupBox groupBox_CarryCar;
        private System.Windows.Forms.RadioButton radioButton_UseTwoCar;
        private System.Windows.Forms.RadioButton radioButton_OnlyUseA;
        private System.Windows.Forms.RadioButton radioButton_OnlyUseB;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox checkBox_S1;
        private System.Windows.Forms.CheckBox checkBox_S2;
        private System.Windows.Forms.CheckBox checkBox_S4;
        private System.Windows.Forms.CheckBox checkBox_S3;
        private System.Windows.Forms.Label label_Logic;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.Label label_time;
        private System.Windows.Forms.TextBox textBox_time;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label_CylinderNum;
        private System.Windows.Forms.TextBox textBox_CylinderNum;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.CheckBox checkBox4;
        private System.Windows.Forms.CheckBox checkBox5;
        private System.Windows.Forms.CheckBox checkBox6;
        private System.Windows.Forms.CheckBox checkBox7;
        private System.Windows.Forms.CheckBox checkBox8;
        private System.Windows.Forms.Button button_OK;
        private System.Windows.Forms.Label label2;
    }
}
