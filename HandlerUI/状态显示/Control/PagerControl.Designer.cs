namespace HandlerUI.状态显示.Control
{
    partial class PagerControl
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
            this.uiPanel1 = new Sunny.UI.UIPanel();
            this.lblPageInfo = new Sunny.UI.UILabel();
            this.btnLast = new Sunny.UI.UIButton();
            this.btnFirst = new Sunny.UI.UIButton();
            this.txtGoToPage = new Sunny.UI.UITextBox();
            this.btnGo = new Sunny.UI.UIButton();
            this.btnNext = new Sunny.UI.UIButton();
            this.btnPrev = new Sunny.UI.UIButton();
            this.uiPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiPanel1
            // 
            this.uiPanel1.Controls.Add(this.lblPageInfo);
            this.uiPanel1.Controls.Add(this.btnLast);
            this.uiPanel1.Controls.Add(this.btnFirst);
            this.uiPanel1.Controls.Add(this.txtGoToPage);
            this.uiPanel1.Controls.Add(this.btnGo);
            this.uiPanel1.Controls.Add(this.btnNext);
            this.uiPanel1.Controls.Add(this.btnPrev);
            this.uiPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiPanel1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPanel1.Location = new System.Drawing.Point(0, 0);
            this.uiPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel1.Name = "uiPanel1";
            this.uiPanel1.Size = new System.Drawing.Size(1178, 48);
            this.uiPanel1.TabIndex = 33;
            this.uiPanel1.Text = null;
            this.uiPanel1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPageInfo
            // 
            this.lblPageInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lblPageInfo.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblPageInfo.ForeColor = System.Drawing.Color.Black;
            this.lblPageInfo.Location = new System.Drawing.Point(709, 9);
            this.lblPageInfo.Name = "lblPageInfo";
            this.lblPageInfo.Size = new System.Drawing.Size(316, 30);
            this.lblPageInfo.Style = Sunny.UI.UIStyle.Custom;
            this.lblPageInfo.TabIndex = 36;
            this.lblPageInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnLast
            // 
            this.btnLast.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLast.FillColor = System.Drawing.Color.Lavender;
            this.btnLast.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnLast.ForeColor = System.Drawing.Color.Black;
            this.btnLast.Location = new System.Drawing.Point(445, 5);
            this.btnLast.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnLast.Name = "btnLast";
            this.btnLast.Size = new System.Drawing.Size(80, 38);
            this.btnLast.TabIndex = 33;
            this.btnLast.Text = "末页";
            this.btnLast.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            // 
            // btnFirst
            // 
            this.btnFirst.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFirst.FillColor = System.Drawing.Color.Lavender;
            this.btnFirst.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnFirst.ForeColor = System.Drawing.Color.Black;
            this.btnFirst.Location = new System.Drawing.Point(152, 5);
            this.btnFirst.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Size = new System.Drawing.Size(80, 38);
            this.btnFirst.TabIndex = 32;
            this.btnFirst.Text = "首页";
            this.btnFirst.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            // 
            // txtGoToPage
            // 
            this.txtGoToPage.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtGoToPage.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtGoToPage.Location = new System.Drawing.Point(635, 7);
            this.txtGoToPage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtGoToPage.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtGoToPage.Name = "txtGoToPage";
            this.txtGoToPage.Padding = new System.Windows.Forms.Padding(5);
            this.txtGoToPage.ShowText = false;
            this.txtGoToPage.Size = new System.Drawing.Size(67, 36);
            this.txtGoToPage.TabIndex = 31;
            this.txtGoToPage.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtGoToPage.Watermark = "";
            // 
            // btnGo
            // 
            this.btnGo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGo.FillColor = System.Drawing.Color.Lavender;
            this.btnGo.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnGo.ForeColor = System.Drawing.Color.Black;
            this.btnGo.Location = new System.Drawing.Point(532, 5);
            this.btnGo.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnGo.Name = "btnGo";
            this.btnGo.Size = new System.Drawing.Size(96, 38);
            this.btnGo.TabIndex = 26;
            this.btnGo.Text = "跳转到";
            this.btnGo.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            // 
            // btnNext
            // 
            this.btnNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNext.FillColor = System.Drawing.Color.Lavender;
            this.btnNext.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnNext.ForeColor = System.Drawing.Color.Black;
            this.btnNext.Location = new System.Drawing.Point(342, 5);
            this.btnNext.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(96, 38);
            this.btnNext.TabIndex = 25;
            this.btnNext.Text = "下一页";
            this.btnNext.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            // 
            // btnPrev
            // 
            this.btnPrev.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrev.FillColor = System.Drawing.Color.Lavender;
            this.btnPrev.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnPrev.ForeColor = System.Drawing.Color.Black;
            this.btnPrev.Location = new System.Drawing.Point(239, 5);
            this.btnPrev.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(96, 38);
            this.btnPrev.TabIndex = 24;
            this.btnPrev.Text = "上一页";
            this.btnPrev.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            // 
            // PagerControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.uiPanel1);
            this.Name = "PagerControl";
            this.Size = new System.Drawing.Size(1178, 48);
            this.uiPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UIButton btnLast;
        private Sunny.UI.UIButton btnFirst;
        private Sunny.UI.UITextBox txtGoToPage;
        private Sunny.UI.UIButton btnGo;
        private Sunny.UI.UIButton btnNext;
        private Sunny.UI.UIButton btnPrev;
        private Sunny.UI.UILabel lblPageInfo;
    }
}
