
using EW.Hanlder.Common.DataGridViews;
using HandlerUI.Fllows;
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
    public partial class TesterDataForm : Form
    {
        private static readonly Lazy<TesterDataForm> _instance = new Lazy<TesterDataForm>(() => new TesterDataForm());
        public static TesterDataForm Instance => _instance.Value;

        DataGridViewHelpers dataGridViewHelpers = new DataGridViewHelpers();
        ProductDataViewer viewer;
        public TesterDataForm()
        {
            InitializeComponent();
            viewer = new ProductDataViewer();
            viewer.SetDataGridView(dataGridView1);
            dataGridViewHelpers.InitializeDataGrid(dataGridView1, true, 20, 11f);
        }

        public void LoadInfo()
        {
            viewer.StartTimers();//DisplayInDataGridView();//

            // 添加标题
            //this.Text = $"最近16次测试结果 - 最后更新时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
        }
         
        private void TesterDataForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                viewer.StopTimers();
                Hide();
                e.Cancel = true;
            }
            catch (Exception ex)
            { 
            }
        }
    }
}
