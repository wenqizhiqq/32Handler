 
using Newtonsoft.Json;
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
    public partial class TrayCategoryForm : Form
    {
        private static readonly Lazy<TrayCategoryForm> _instance = new Lazy<TrayCategoryForm>(() => new TrayCategoryForm());
        public static TrayCategoryForm Instance => _instance.Value;

        private DateTime _lastConfigReadTime = DateTime.MinValue;
        private const int CONFIG_CACHE_TIMEOUT_MINUTES = 5; // 配置缓存5分钟

        public TrayCategoryForm()
        {
            InitializeComponent(); 
        }

        public void LoadInfo()
        { }


        private void TrayCategoryForm_FormClosing(object sender, FormClosingEventArgs e)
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
 
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED
                return cp;
            }
        }
    }
}