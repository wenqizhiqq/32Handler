 
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI.状态显示.UI
{
    public partial class HourStatisticsForm : Form
    {
        private static readonly Lazy<HourStatisticsForm> _instance = new Lazy<HourStatisticsForm>(() => new HourStatisticsForm());
        public static HourStatisticsForm Instance => _instance.Value;

        public HourStatisticsForm()
        {
            InitializeComponent();
        }

        private void HourStatisticsForm_Load(object sender, EventArgs e)
        {
        }

        public void LoadInfo()
        { 
        }

        private void HourStatisticsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            { 
                Hide();
                e.Cancel = true;
            }
            catch (Exception ex)
            { 
            }
        }

        /// <summary>
        /// 设置控件窗体双缓冲,防止闪屏
        /// </summary>
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }
    }


}
