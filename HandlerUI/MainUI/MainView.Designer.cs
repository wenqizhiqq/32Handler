namespace HandlerUI
{
    partial class MainView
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
            this.comboBox_VarietyName = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.RunMode = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.dataGridView_TestSite = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label_AllProductCount = new System.Windows.Forms.Label();
            this.label_TestTime = new System.Windows.Forms.Label();
            this.label_CycleTime = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label_IndexTime = new System.Windows.Forms.Label();
            this.label_WarnProductCount = new System.Windows.Forms.Label();
            this.label_UPH = new System.Windows.Forms.Label();
            this.label_NgProductCount = new System.Windows.Forms.Label();
            this.label_YieldPercentage = new System.Windows.Forms.Label();
            this.label1_OkProductCount = new System.Windows.Forms.Label();
            this.textBox_Customer = new System.Windows.Forms.TextBox();
            this.textBox_SubBatchNumber = new System.Windows.Forms.TextBox();
            this.textBox_BatchNumber = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label_OKNum = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label_p1 = new System.Windows.Forms.Label();
            this.label_PressureF = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            this.StatusText = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label_p2 = new System.Windows.Forms.Label();
            this.label_PressureB = new System.Windows.Forms.Label();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.检测取料 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.trayStatus_Fix3 = new HandlerUI.TrayStatus();
            this.trayStatus_Auto3 = new HandlerUI.TrayStatus();
            this.trayStatus_Fix2 = new HandlerUI.TrayStatus();
            this.trayStatus_Fix1 = new HandlerUI.TrayStatus();
            this.trayStatus_Auto2 = new HandlerUI.TrayStatus();
            this.trayStatus_Auto1 = new HandlerUI.TrayStatus();
            this.trayStatus_Load = new HandlerUI.TrayStatus();
            this.trayStatus_Temp2 = new HandlerUI.TrayStatus();
            this.trayStatus_Temp1 = new HandlerUI.TrayStatus();
            this.groupBox4.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_TestSite)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // comboBox_VarietyName
            // 
            this.comboBox_VarietyName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_VarietyName.FormattingEnabled = true;
            this.comboBox_VarietyName.Location = new System.Drawing.Point(55, 16);
            this.comboBox_VarietyName.Name = "comboBox_VarietyName";
            this.comboBox_VarietyName.Size = new System.Drawing.Size(273, 20);
            this.comboBox_VarietyName.TabIndex = 10;
            this.comboBox_VarietyName.SelectedIndexChanged += new System.EventHandler(this.comboBox_VarietyName_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label6.Location = new System.Drawing.Point(3, 14);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(46, 22);
            this.label6.TabIndex = 9;
            this.label6.Text = "品种";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // RunMode
            // 
            this.RunMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RunMode.Font = new System.Drawing.Font("微软雅黑", 13F);
            this.RunMode.ForeColor = System.Drawing.SystemColors.ControlText;
            this.RunMode.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.RunMode.Location = new System.Drawing.Point(3, 17);
            this.RunMode.Name = "RunMode";
            this.RunMode.Padding = new System.Windows.Forms.Padding(10);
            this.RunMode.Size = new System.Drawing.Size(194, 80);
            this.RunMode.TabIndex = 0;
            this.RunMode.Text = "正常生产";
            this.RunMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.RunMode);
            this.groupBox4.Location = new System.Drawing.Point(206, 3);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(200, 100);
            this.groupBox4.TabIndex = 12;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "运行模式";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.comboBox_VarietyName);
            this.groupBox1.Location = new System.Drawing.Point(3, 103);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(403, 44);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(334, 15);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(65, 22);
            this.button1.TabIndex = 11;
            this.button1.Text = "远程品种";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dataGridView_TestSite
            // 
            this.dataGridView_TestSite.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_TestSite.Location = new System.Drawing.Point(3, 154);
            this.dataGridView_TestSite.Name = "dataGridView_TestSite";
            this.dataGridView_TestSite.RowTemplate.Height = 23;
            this.dataGridView_TestSite.Size = new System.Drawing.Size(403, 175);
            this.dataGridView_TestSite.TabIndex = 14;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label_AllProductCount);
            this.groupBox2.Controls.Add(this.label_TestTime);
            this.groupBox2.Controls.Add(this.label_CycleTime);
            this.groupBox2.Controls.Add(this.label24);
            this.groupBox2.Controls.Add(this.label_IndexTime);
            this.groupBox2.Controls.Add(this.label_WarnProductCount);
            this.groupBox2.Controls.Add(this.label_UPH);
            this.groupBox2.Controls.Add(this.label_NgProductCount);
            this.groupBox2.Controls.Add(this.label_YieldPercentage);
            this.groupBox2.Controls.Add(this.label1_OkProductCount);
            this.groupBox2.Controls.Add(this.textBox_Customer);
            this.groupBox2.Controls.Add(this.textBox_SubBatchNumber);
            this.groupBox2.Controls.Add(this.textBox_BatchNumber);
            this.groupBox2.Controls.Add(this.label17);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label_OKNum);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.button4);
            this.groupBox2.Controls.Add(this.button3);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Location = new System.Drawing.Point(409, 64);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(372, 265);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "数据统计";
            // 
            // label_AllProductCount
            // 
            this.label_AllProductCount.BackColor = System.Drawing.Color.Brown;
            this.label_AllProductCount.Location = new System.Drawing.Point(267, 240);
            this.label_AllProductCount.Name = "label_AllProductCount";
            this.label_AllProductCount.Size = new System.Drawing.Size(73, 23);
            this.label_AllProductCount.TabIndex = 28;
            this.label_AllProductCount.Tag = "_AllProductCount";
            this.label_AllProductCount.Text = "100";
            this.label_AllProductCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_TestTime
            // 
            this.label_TestTime.BackColor = System.Drawing.Color.DarkGray;
            this.label_TestTime.Location = new System.Drawing.Point(92, 240);
            this.label_TestTime.Name = "label_TestTime";
            this.label_TestTime.Size = new System.Drawing.Size(73, 23);
            this.label_TestTime.TabIndex = 27;
            this.label_TestTime.Tag = "_TestTime";
            this.label_TestTime.Text = "88";
            this.label_TestTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_CycleTime
            // 
            this.label_CycleTime.BackColor = System.Drawing.Color.DarkGray;
            this.label_CycleTime.Location = new System.Drawing.Point(267, 209);
            this.label_CycleTime.Name = "label_CycleTime";
            this.label_CycleTime.Size = new System.Drawing.Size(73, 23);
            this.label_CycleTime.TabIndex = 26;
            this.label_CycleTime.Tag = "_CycleTime";
            this.label_CycleTime.Text = "77";
            this.label_CycleTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label24
            // 
            this.label24.BackColor = System.Drawing.Color.DarkGray;
            this.label24.Location = new System.Drawing.Point(92, 209);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(73, 23);
            this.label24.TabIndex = 25;
            this.label24.Text = "00:00:59";
            this.label24.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_IndexTime
            // 
            this.label_IndexTime.BackColor = System.Drawing.Color.DarkGray;
            this.label_IndexTime.Location = new System.Drawing.Point(267, 178);
            this.label_IndexTime.Name = "label_IndexTime";
            this.label_IndexTime.Size = new System.Drawing.Size(73, 23);
            this.label_IndexTime.TabIndex = 24;
            this.label_IndexTime.Tag = "_IndexTime";
            this.label_IndexTime.Text = "66";
            this.label_IndexTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_WarnProductCount
            // 
            this.label_WarnProductCount.BackColor = System.Drawing.Color.DarkGray;
            this.label_WarnProductCount.Location = new System.Drawing.Point(92, 178);
            this.label_WarnProductCount.Name = "label_WarnProductCount";
            this.label_WarnProductCount.Size = new System.Drawing.Size(73, 23);
            this.label_WarnProductCount.TabIndex = 23;
            this.label_WarnProductCount.Tag = "_WarnProductCount";
            this.label_WarnProductCount.Text = "1";
            this.label_WarnProductCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_UPH
            // 
            this.label_UPH.BackColor = System.Drawing.Color.DarkGray;
            this.label_UPH.Location = new System.Drawing.Point(267, 147);
            this.label_UPH.Name = "label_UPH";
            this.label_UPH.Size = new System.Drawing.Size(73, 23);
            this.label_UPH.TabIndex = 22;
            this.label_UPH.Tag = "_UPH";
            this.label_UPH.Text = "15000";
            this.label_UPH.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_NgProductCount
            // 
            this.label_NgProductCount.BackColor = System.Drawing.Color.Red;
            this.label_NgProductCount.Location = new System.Drawing.Point(92, 147);
            this.label_NgProductCount.Name = "label_NgProductCount";
            this.label_NgProductCount.Size = new System.Drawing.Size(73, 23);
            this.label_NgProductCount.TabIndex = 21;
            this.label_NgProductCount.Tag = "_NgProductCount";
            this.label_NgProductCount.Text = "0";
            this.label_NgProductCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_YieldPercentage
            // 
            this.label_YieldPercentage.BackColor = System.Drawing.Color.Lime;
            this.label_YieldPercentage.Location = new System.Drawing.Point(267, 116);
            this.label_YieldPercentage.Name = "label_YieldPercentage";
            this.label_YieldPercentage.Size = new System.Drawing.Size(73, 23);
            this.label_YieldPercentage.TabIndex = 20;
            this.label_YieldPercentage.Tag = "_YieldPercentage";
            this.label_YieldPercentage.Text = "100%";
            this.label_YieldPercentage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1_OkProductCount
            // 
            this.label1_OkProductCount.BackColor = System.Drawing.Color.Lime;
            this.label1_OkProductCount.Location = new System.Drawing.Point(92, 116);
            this.label1_OkProductCount.Name = "label1_OkProductCount";
            this.label1_OkProductCount.Size = new System.Drawing.Size(73, 23);
            this.label1_OkProductCount.TabIndex = 19;
            this.label1_OkProductCount.Tag = "_OkProductCount";
            this.label1_OkProductCount.Text = "100";
            this.label1_OkProductCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox_Customer
            // 
            this.textBox_Customer.Location = new System.Drawing.Point(96, 79);
            this.textBox_Customer.Name = "textBox_Customer";
            this.textBox_Customer.Size = new System.Drawing.Size(267, 21);
            this.textBox_Customer.TabIndex = 18;
            this.textBox_Customer.Tag = "_Customer";
            // 
            // textBox_SubBatchNumber
            // 
            this.textBox_SubBatchNumber.Location = new System.Drawing.Point(96, 52);
            this.textBox_SubBatchNumber.Name = "textBox_SubBatchNumber";
            this.textBox_SubBatchNumber.Size = new System.Drawing.Size(267, 21);
            this.textBox_SubBatchNumber.TabIndex = 17;
            this.textBox_SubBatchNumber.Tag = "_SubBatchNumber";
            // 
            // textBox_BatchNumber
            // 
            this.textBox_BatchNumber.Location = new System.Drawing.Point(96, 25);
            this.textBox_BatchNumber.Name = "textBox_BatchNumber";
            this.textBox_BatchNumber.Size = new System.Drawing.Size(267, 21);
            this.textBox_BatchNumber.TabIndex = 16;
            this.textBox_BatchNumber.Tag = "_BatchNumber";
            // 
            // label17
            // 
            this.label17.Location = new System.Drawing.Point(171, 240);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(90, 23);
            this.label17.TabIndex = 15;
            this.label17.Text = "总数:";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label14
            // 
            this.label14.Location = new System.Drawing.Point(7, 240);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(79, 23);
            this.label14.TabIndex = 14;
            this.label14.Text = "Test.T:";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label13
            // 
            this.label13.Location = new System.Drawing.Point(171, 209);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(90, 23);
            this.label13.TabIndex = 13;
            this.label13.Text = "Cycle.T:";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label12
            // 
            this.label12.Location = new System.Drawing.Point(171, 178);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(90, 23);
            this.label12.TabIndex = 12;
            this.label12.Text = "Index.T:";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            this.label11.Location = new System.Drawing.Point(7, 209);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(79, 23);
            this.label11.TabIndex = 11;
            this.label11.Text = "时间:";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            this.label10.Location = new System.Drawing.Point(7, 178);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(79, 23);
            this.label10.TabIndex = 10;
            this.label10.Text = "处理数:";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.Location = new System.Drawing.Point(171, 147);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(90, 23);
            this.label8.TabIndex = 9;
            this.label8.Text = "UPH:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.Location = new System.Drawing.Point(7, 147);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(79, 23);
            this.label9.TabIndex = 8;
            this.label9.Text = "次品数:";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(171, 116);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(90, 23);
            this.label7.TabIndex = 7;
            this.label7.Text = "良率:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_OKNum
            // 
            this.label_OKNum.Location = new System.Drawing.Point(7, 116);
            this.label_OKNum.Name = "label_OKNum";
            this.label_OKNum.Size = new System.Drawing.Size(79, 23);
            this.label_OKNum.TabIndex = 6;
            this.label_OKNum.Text = "良品数:";
            this.label_OKNum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(7, 85);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 23);
            this.label4.TabIndex = 5;
            this.label4.Text = "客户:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(7, 54);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 23);
            this.label3.TabIndex = 4;
            this.label3.Text = "子批号:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(7, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 23);
            this.label2.TabIndex = 3;
            this.label2.Text = "批次号:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(288, -1);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 23);
            this.button4.TabIndex = 2;
            this.button4.Text = "清零";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(192, -1);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 1;
            this.button3.Text = "结批";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(96, -1);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 0;
            this.button2.Text = "开批";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label_p1
            // 
            this.label_p1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_p1.Location = new System.Drawing.Point(4, 1);
            this.label_p1.Name = "label_p1";
            this.label_p1.Size = new System.Drawing.Size(115, 25);
            this.label_p1.TabIndex = 16;
            this.label_p1.Text = "压力_前检测(kgf)";
            this.label_p1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_PressureF
            // 
            this.label_PressureF.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.label_PressureF.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_PressureF.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_PressureF.Location = new System.Drawing.Point(4, 27);
            this.label_PressureF.Name = "label_PressureF";
            this.label_PressureF.Size = new System.Drawing.Size(115, 26);
            this.label_PressureF.TabIndex = 17;
            this.label_PressureF.Text = "6.6";
            this.label_PressureF.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label15
            // 
            this.label15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label15.Location = new System.Drawing.Point(4, 1);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(115, 25);
            this.label15.TabIndex = 18;
            this.label15.Text = "GBIP状态";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label16
            // 
            this.label16.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.label16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label16.Font = new System.Drawing.Font("宋体", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label16.Location = new System.Drawing.Point(4, 27);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(115, 26);
            this.label16.TabIndex = 19;
            this.label16.Text = "在线";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // StatusText
            // 
            this.StatusText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.StatusText.Font = new System.Drawing.Font("微软雅黑", 13F);
            this.StatusText.ForeColor = System.Drawing.SystemColors.ControlText;
            this.StatusText.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.StatusText.Location = new System.Drawing.Point(3, 17);
            this.StatusText.Name = "StatusText";
            this.StatusText.Padding = new System.Windows.Forms.Padding(10);
            this.StatusText.Size = new System.Drawing.Size(194, 80);
            this.StatusText.TabIndex = 0;
            this.StatusText.Text = "未复位";
            this.StatusText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.StatusText);
            this.groupBox3.Location = new System.Drawing.Point(3, 3);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(200, 100);
            this.groupBox3.TabIndex = 11;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "运行状态";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.label_p1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label_PressureF, 0, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(408, 6);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(123, 54);
            this.tableLayoutPanel1.TabIndex = 30;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.label_p2, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.label_PressureB, 0, 1);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(537, 6);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(123, 54);
            this.tableLayoutPanel2.TabIndex = 31;
            // 
            // label_p2
            // 
            this.label_p2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_p2.Location = new System.Drawing.Point(4, 1);
            this.label_p2.Name = "label_p2";
            this.label_p2.Size = new System.Drawing.Size(115, 25);
            this.label_p2.TabIndex = 16;
            this.label_p2.Text = "压力_后检测(kgf)";
            this.label_p2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_PressureB
            // 
            this.label_PressureB.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.label_PressureB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_PressureB.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.label_PressureB.Location = new System.Drawing.Point(4, 27);
            this.label_PressureB.Name = "label_PressureB";
            this.label_PressureB.Size = new System.Drawing.Size(115, 26);
            this.label_PressureB.TabIndex = 17;
            this.label_PressureB.Text = "8.8";
            this.label_PressureB.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.label15, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.label16, 0, 1);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(658, 6);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 2;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(123, 54);
            this.tableLayoutPanel3.TabIndex = 32;
            // 
            // 检测取料
            // 
            this.检测取料.Location = new System.Drawing.Point(524, 386);
            this.检测取料.Name = "检测取料";
            this.检测取料.Size = new System.Drawing.Size(75, 23);
            this.检测取料.TabIndex = 33;
            this.检测取料.Text = "启动";
            this.检测取料.UseVisualStyleBackColor = true;
            this.检测取料.Visible = false;
            this.检测取料.Click += new System.EventHandler(this.检测取料_Click);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(631, 386);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(75, 23);
            this.button6.TabIndex = 34;
            this.button6.Text = "重置吸嘴";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // trayStatus_Fix3
            // 
            this.trayStatus_Fix3._TrayName = null;
            this.trayStatus_Fix3.BackColor = System.Drawing.SystemColors.ControlDark;
            this.trayStatus_Fix3.Location = new System.Drawing.Point(337, 421);
            this.trayStatus_Fix3.Name = "trayStatus_Fix3";
            this.trayStatus_Fix3.Size = new System.Drawing.Size(65, 76);
            this.trayStatus_Fix3.TabIndex = 36;
            this.trayStatus_Fix3.Tag = "Fix3";
            // 
            // trayStatus_Auto3
            // 
            this.trayStatus_Auto3._TrayName = null;
            this.trayStatus_Auto3.BackColor = System.Drawing.SystemColors.ControlDark;
            this.trayStatus_Auto3.Location = new System.Drawing.Point(337, 334);
            this.trayStatus_Auto3.Name = "trayStatus_Auto3";
            this.trayStatus_Auto3.Size = new System.Drawing.Size(65, 76);
            this.trayStatus_Auto3.TabIndex = 35;
            this.trayStatus_Auto3.Tag = "Auto3";
            // 
            // trayStatus_Fix2
            // 
            this.trayStatus_Fix2._TrayName = null;
            this.trayStatus_Fix2.BackColor = System.Drawing.SystemColors.ControlDark;
            this.trayStatus_Fix2.Location = new System.Drawing.Point(254, 421);
            this.trayStatus_Fix2.Name = "trayStatus_Fix2";
            this.trayStatus_Fix2.Size = new System.Drawing.Size(65, 76);
            this.trayStatus_Fix2.TabIndex = 26;
            this.trayStatus_Fix2.Tag = "Fix2";
            // 
            // trayStatus_Fix1
            // 
            this.trayStatus_Fix1._TrayName = null;
            this.trayStatus_Fix1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.trayStatus_Fix1.Location = new System.Drawing.Point(171, 421);
            this.trayStatus_Fix1.Name = "trayStatus_Fix1";
            this.trayStatus_Fix1.Size = new System.Drawing.Size(65, 76);
            this.trayStatus_Fix1.TabIndex = 25;
            this.trayStatus_Fix1.Tag = "Fix1";
            // 
            // trayStatus_Auto2
            // 
            this.trayStatus_Auto2._TrayName = null;
            this.trayStatus_Auto2.BackColor = System.Drawing.SystemColors.ControlDark;
            this.trayStatus_Auto2.Location = new System.Drawing.Point(254, 334);
            this.trayStatus_Auto2.Name = "trayStatus_Auto2";
            this.trayStatus_Auto2.Size = new System.Drawing.Size(65, 76);
            this.trayStatus_Auto2.TabIndex = 24;
            this.trayStatus_Auto2.Tag = "Auto2";
            // 
            // trayStatus_Auto1
            // 
            this.trayStatus_Auto1._TrayName = null;
            this.trayStatus_Auto1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.trayStatus_Auto1.Location = new System.Drawing.Point(171, 335);
            this.trayStatus_Auto1.Name = "trayStatus_Auto1";
            this.trayStatus_Auto1.Size = new System.Drawing.Size(65, 76);
            this.trayStatus_Auto1.TabIndex = 23;
            this.trayStatus_Auto1.Tag = "Auto1";
            // 
            // trayStatus_Load
            // 
            this.trayStatus_Load._TrayName = null;
            this.trayStatus_Load.BackColor = System.Drawing.SystemColors.ControlDark;
            this.trayStatus_Load.Location = new System.Drawing.Point(38, 421);
            this.trayStatus_Load.Name = "trayStatus_Load";
            this.trayStatus_Load.Size = new System.Drawing.Size(65, 76);
            this.trayStatus_Load.TabIndex = 22;
            this.trayStatus_Load.Tag = "Load";
            // 
            // trayStatus_Temp2
            // 
            this.trayStatus_Temp2._TrayName = null;
            this.trayStatus_Temp2.BackColor = System.Drawing.SystemColors.ControlDark;
            this.trayStatus_Temp2.Location = new System.Drawing.Point(88, 335);
            this.trayStatus_Temp2.Name = "trayStatus_Temp2";
            this.trayStatus_Temp2.Size = new System.Drawing.Size(65, 76);
            this.trayStatus_Temp2.TabIndex = 21;
            this.trayStatus_Temp2.Tag = "Temp2";
            // 
            // trayStatus_Temp1
            // 
            this.trayStatus_Temp1._TrayName = null;
            this.trayStatus_Temp1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.trayStatus_Temp1.Location = new System.Drawing.Point(5, 334);
            this.trayStatus_Temp1.Name = "trayStatus_Temp1";
            this.trayStatus_Temp1.Size = new System.Drawing.Size(65, 76);
            this.trayStatus_Temp1.TabIndex = 20;
            this.trayStatus_Temp1.Tag = "Temp1";
            // 
            // MainView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.trayStatus_Fix3);
            this.Controls.Add(this.trayStatus_Auto3);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.检测取料);
            this.Controls.Add(this.tableLayoutPanel3);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.trayStatus_Fix2);
            this.Controls.Add(this.trayStatus_Fix1);
            this.Controls.Add(this.trayStatus_Auto2);
            this.Controls.Add(this.trayStatus_Auto1);
            this.Controls.Add(this.trayStatus_Load);
            this.Controls.Add(this.trayStatus_Temp2);
            this.Controls.Add(this.trayStatus_Temp1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.dataGridView_TestSite);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Name = "MainView";
            this.Size = new System.Drawing.Size(785, 579);
            this.Load += new System.EventHandler(this.MainView_Load);
            this.groupBox4.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_TestSite)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBox_VarietyName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label RunMode;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridView_TestSite;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label_p1;
        private System.Windows.Forms.Label label_PressureF;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label_OKNum;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private TrayStatus trayStatus_Temp1;
        private TrayStatus trayStatus_Temp2;
        private TrayStatus trayStatus_Load;
        private TrayStatus trayStatus_Auto1;
        private TrayStatus trayStatus_Fix2;
        private TrayStatus trayStatus_Fix1;
        private TrayStatus trayStatus_Auto2;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox textBox_Customer;
        private System.Windows.Forms.TextBox textBox_SubBatchNumber;
        private System.Windows.Forms.TextBox textBox_BatchNumber;
        private System.Windows.Forms.Label label1_OkProductCount;
        private System.Windows.Forms.Label label_NgProductCount;
        private System.Windows.Forms.Label label_YieldPercentage;
        private System.Windows.Forms.Label label_UPH;
        private System.Windows.Forms.Label label_AllProductCount;
        private System.Windows.Forms.Label label_TestTime;
        private System.Windows.Forms.Label label_CycleTime;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label_IndexTime;
        private System.Windows.Forms.Label label_WarnProductCount;
        private System.Windows.Forms.Label StatusText;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label label_p2;
        private System.Windows.Forms.Label label_PressureB;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Button 检测取料;
        private System.Windows.Forms.Button button6;
        private TrayStatus trayStatus_Fix3;
        private TrayStatus trayStatus_Auto3;
    }
}
