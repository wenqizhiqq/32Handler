
using Ew.Data.Models.Models;
using EW.Hanlder.Common.DataGridViews; 
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace HandlerUI.状态显示.UI
{
    public partial class NewJamData_Form : Form
    {
        private static readonly Lazy<NewJamData_Form> _instance = new Lazy<NewJamData_Form>(() => new NewJamData_Form());
        public static NewJamData_Form Instance => _instance.Value;

        DataGridViewHelpers dataGridViewHelpers = new DataGridViewHelpers();
        private ProductQueryParams _queryParams = new ProductQueryParams();
        CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        public NewJamData_Form()
        {
            InitializeComponent();
            dataGridViewHelpers.InitializeDataGrid(data_jamstaitistics);
            //InitializeDataGridView(data_jamstaitistics);
            this.DoubleBuffered = true;
        }


        public void LoadData()
        {
            //Task.Run(() =>
            //{
            //    try
            //    {
            //        // 构建查询条件
            //        var conditionsAlarmInfo = new List<Expression<Func<MvcSolution.Data.AlarmInfo, bool>>>();

            //        //var dt_start_time = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd" + " 00:00:00"));//DateTime.Now.ToString("yyyy-MM-dd"
            //        //var dt_end_time = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd" + " 23:59:59"));
            //        // 获取当天日期范围（从00:00:00到23:59:59）
            //        var today = DateTime.Today;
            //        var dt_start_time = today;
            //        var dt_end_time = today.AddDays(1).AddSeconds(-1);


            //        var statsByModule = AlarmInfoService.Instance.GetAlarmStatsByGroup(
            //           conditionsAlarmInfo,
            //           dt_start_time,
            //           dt_end_time,
            //         StatisticsMode.ModModlule);

            //        if (statsByModule == null || statsByModule.Count<= 0)
            //        {
            //            return;
            //        }
            //        if (statsByModule != null)
            //        {
            //            for (int i = 0; i < statsByModule.Count; i++)
            //            {
            //                var item = statsByModule[i];
            //                item.Index = i + 1;

            //                // 计算百分比并格式化为两位小数
            //                if (item.TotalCount > 0)
            //                {
            //                    double percentage = (double)item.JamCount / item.TotalCount * 100;
            //                    item.Percent = percentage.ToString("F2");
            //                }
            //                else
            //                {
            //                    item.Percent = "0.00";
            //                }
                        
            //            }
            //        }
            //        if (data_jamstaitistics.InvokeRequired)
            //        {
            //            data_jamstaitistics.BeginInvoke(() =>
            //            {
            //                data_jamstaitistics.DataSource = statsByModule;
            //            });
            //        }
            //        else
            //        {
            //            data_jamstaitistics.DataSource = statsByModule;
            //        }

            //    }
            //    catch (Exception ex)
            //    {
            //        LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"加载数据失败：{MethodBase.GetCurrentMethod().Name}{ex.Message}{ex.StackTrace}");
            //    }
            //});
        }


        private void RecordData_Form_Load(object sender, EventArgs e)
        {

        }

        private void RecordData_Form_FormClosing(object sender, FormClosingEventArgs e)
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

        JamData_Form jamData_Form;
        private void 详细ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (jamData_Form == null)
            {
                jamData_Form = new JamData_Form();
            }
            jamData_Form.LoadData();
            jamData_Form.Show();
            this.Hide();
        }
    }


}