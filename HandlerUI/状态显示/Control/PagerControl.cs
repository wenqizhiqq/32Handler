using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI.状态显示.Control
{
    public partial class PagerControl : UserControl
    {
        public event EventHandler PageChanged;
        private int _totalCount = 0;
        private int _currentPage = 1;
        private int _totalPages = 1;
        private int _pageSize = 20;
        public PagerControl()
        {
            InitializeComponent();
            InitializePageInfo();
        }

        private void InitializePageInfo()
        {

            this.btnFirst.Click += (s, e) => CurrentPage = 1;


            this.btnPrev.Click += (s, e) => CurrentPage--;
             
            this.btnNext.Click += (s, e) => CurrentPage++;

            this.btnLast.Click += (s, e) => CurrentPage = TotalPages;

            this.btnGo.Click += (s, e) =>
            {
                if (int.TryParse(txtGoToPage.Text, out int page))
                {
                    // 1. 修正页码范围
                    _currentPage = Math.Max(1, Math.Min(page, TotalPages));

                    // 2. 更新控件状态
                    UpdatePagerStatus();

                    // 3. 清空跳转文本框（可选）
                    txtGoToPage.Text = "";

                    // 4. 触发页面变更事件
                    PageChanged?.Invoke(this, EventArgs.Empty);
                } 
            }; 
        }

        public int TotalCount
        {
            get => _totalCount;
            set
            {
                _totalCount = Math.Max(0, value);
                UpdatePagerStatus();
            }
        }

        public int CurrentPage
        {
            get => _currentPage;
            set
            {
                _currentPage = value < 1 ? 1 : (value > TotalPages ? TotalPages : value);
                UpdatePagerStatus();
                PageChanged?.Invoke(this, EventArgs.Empty);
            }
        }


        /// <summary>
        /// 每页记录数 (默认20)
        /// </summary>
        public int PageSize
        {
            get => _pageSize;
            set
            {
                if (value < 1)
                    throw new ArgumentOutOfRangeException("PageSize不能小于1");

                //  if (_pageSize != value)
                {
                    _pageSize = value;
                    // 重新计算总页数
                    //TotalCount = _totalCount; // 触发重新计算
                }
            }
        }


        public int TotalPages
        {
            get => _totalPages;
            set
            {
                _totalPages = Math.Max(1, value);
                UpdatePagerStatus();
            }
        }

        private void UpdatePagerStatus()
        {
            if (lblPageInfo.InvokeRequired)
            {
                lblPageInfo.Invoke(new Action(UpdatePagerStatus));
                return;
            }
            lblPageInfo.Text = $"第 {CurrentPage} 页 / 共 {TotalPages} 页 (总计 {TotalCount} 条)";
            //lblPageInfo.Text = $"第 {CurrentPage} 页 / 共 {TotalPages} 页  共{tot}";
            //lblPageInfo.Text = $"第 {CurrentPage} 页 / 共 {TotalPages} 页";
            btnFirst.Enabled = btnPrev.Enabled = CurrentPage > 1;
            btnNext.Enabled = btnLast.Enabled = CurrentPage < TotalPages;
        }
    }
}
