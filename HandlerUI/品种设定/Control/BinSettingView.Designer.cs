using System;

namespace HandlerUI.品种设定.Control
{
    partial class BinSettingView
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

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.button_OK = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.comboBox_PassBin = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBox_OpenBin = new System.Windows.Forms.ComboBox();
            this.checkBox_Retest = new System.Windows.Forms.CheckBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btn_binYield_Ctrl = new System.Windows.Forms.Button();
            this.binSetingGrid_OnLine = new HandlerUI.品种设定.Control.BinSetingGrid();
            this.binSetingGrid_OnLineReTest = new HandlerUI.品种设定.Control.BinSetingGrid();
            this.binSetingGrid_OffLine = new HandlerUI.品种设定.Control.BinSetingGrid();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // button_OK
            // 
            this.button_OK.Font = new System.Drawing.Font("宋体", 12F);
            this.button_OK.Location = new System.Drawing.Point(637, 545);
            this.button_OK.Name = "button_OK";
            this.button_OK.Size = new System.Drawing.Size(100, 36);
            this.button_OK.TabIndex = 1;
            this.button_OK.Text = "应用";
            this.button_OK.UseVisualStyleBackColor = true;
            this.button_OK.Click += new System.EventHandler(this.button_OK_Click);
            // 
            // label3
            // 
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("宋体", 12F);
            this.label3.Location = new System.Drawing.Point(69, 514);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 26);
            this.label3.TabIndex = 4;
            this.label3.Text = "Pass Bin";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // comboBox_PassBin
            // 
            this.comboBox_PassBin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_PassBin.Font = new System.Drawing.Font("宋体", 12F);
            this.comboBox_PassBin.FormattingEnabled = true;
            this.comboBox_PassBin.Location = new System.Drawing.Point(164, 516);
            this.comboBox_PassBin.Name = "comboBox_PassBin";
            this.comboBox_PassBin.Size = new System.Drawing.Size(70, 24);
            this.comboBox_PassBin.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("宋体", 12F);
            this.label4.Location = new System.Drawing.Point(256, 514);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 26);
            this.label4.TabIndex = 6;
            this.label4.Text = "Open Bin";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // comboBox_OpenBin
            // 
            this.comboBox_OpenBin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_OpenBin.Font = new System.Drawing.Font("宋体", 12F);
            this.comboBox_OpenBin.FormattingEnabled = true;
            this.comboBox_OpenBin.Location = new System.Drawing.Point(350, 516);
            this.comboBox_OpenBin.Name = "comboBox_OpenBin";
            this.comboBox_OpenBin.Size = new System.Drawing.Size(70, 24);
            this.comboBox_OpenBin.TabIndex = 7;
            // 
            // checkBox_Retest
            // 
            this.checkBox_Retest.Font = new System.Drawing.Font("宋体", 11F);
            this.checkBox_Retest.Location = new System.Drawing.Point(430, 518);
            this.checkBox_Retest.Name = "checkBox_Retest";
            this.checkBox_Retest.Size = new System.Drawing.Size(189, 20);
            this.checkBox_Retest.TabIndex = 8;
            this.checkBox_Retest.Text = "重测(Double Contact)";
            this.checkBox_Retest.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1128, 505);
            this.tabControl1.TabIndex = 9;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.binSetingGrid_OnLine);
            this.tabPage1.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1120, 479);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "OnLine";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.binSetingGrid_OnLineReTest);
            this.tabPage2.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1120, 484);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Online-ReTest";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.binSetingGrid_OffLine);
            this.tabPage3.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1120, 484);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Offline";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // btn_binYield_Ctrl
            // 
            this.btn_binYield_Ctrl.BackColor = System.Drawing.Color.SeaGreen;
            this.btn_binYield_Ctrl.Font = new System.Drawing.Font("宋体", 12F);
            this.btn_binYield_Ctrl.ForeColor = System.Drawing.Color.White;
            this.btn_binYield_Ctrl.Location = new System.Drawing.Point(67, 551);
            this.btn_binYield_Ctrl.Name = "btn_binYield_Ctrl";
            this.btn_binYield_Ctrl.Size = new System.Drawing.Size(156, 38);
            this.btn_binYield_Ctrl.TabIndex = 1;
            this.btn_binYield_Ctrl.Text = "Bin Yield Ctrl";
            this.btn_binYield_Ctrl.UseVisualStyleBackColor = false;
            this.btn_binYield_Ctrl.Click += new System.EventHandler(this.btn_binYield_Ctrl_Click);
            // 
            // binSetingGrid_OnLine
            // 
            this.binSetingGrid_OnLine.Dock = System.Windows.Forms.DockStyle.Fill;
            this.binSetingGrid_OnLine.Location = new System.Drawing.Point(3, 3);
            this.binSetingGrid_OnLine.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.binSetingGrid_OnLine.Name = "binSetingGrid_OnLine";
            this.binSetingGrid_OnLine.Size = new System.Drawing.Size(1114, 473);
            this.binSetingGrid_OnLine.TabIndex = 0;
            // 
            // binSetingGrid_OnLineReTest
            // 
            this.binSetingGrid_OnLineReTest.Dock = System.Windows.Forms.DockStyle.Fill;
            this.binSetingGrid_OnLineReTest.Location = new System.Drawing.Point(3, 3);
            this.binSetingGrid_OnLineReTest.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.binSetingGrid_OnLineReTest.Name = "binSetingGrid_OnLineReTest";
            this.binSetingGrid_OnLineReTest.Size = new System.Drawing.Size(1114, 478);
            this.binSetingGrid_OnLineReTest.TabIndex = 0;
            // 
            // binSetingGrid_OffLine
            // 
            this.binSetingGrid_OffLine.Dock = System.Windows.Forms.DockStyle.Fill;
            this.binSetingGrid_OffLine.Location = new System.Drawing.Point(3, 3);
            this.binSetingGrid_OffLine.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.binSetingGrid_OffLine.Name = "binSetingGrid_OffLine";
            this.binSetingGrid_OffLine.Size = new System.Drawing.Size(1114, 478);
            this.binSetingGrid_OffLine.TabIndex = 0;
            // 
            // BinSettingView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btn_binYield_Ctrl);
            this.Controls.Add(this.button_OK);
            this.Controls.Add(this.comboBox_OpenBin);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.checkBox_Retest);
            this.Controls.Add(this.comboBox_PassBin);
            this.Name = "BinSettingView";
            this.Size = new System.Drawing.Size(1128, 602);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

  
        #endregion
        private System.Windows.Forms.Button button_OK;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboBox_PassBin;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBox_OpenBin;
        private System.Windows.Forms.CheckBox checkBox_Retest;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private BinSetingGrid binSetingGrid_OnLine;
        private BinSetingGrid binSetingGrid_OnLineReTest;
        private BinSetingGrid binSetingGrid_OffLine;
        private System.Windows.Forms.Button btn_binYield_Ctrl;
    }
}
