
using Ew.Data.Enums;
using Ew.Data.Models.Models;
using HandlerUI.状态显示.Control;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System.Windows.Forms;

namespace HandlerUI.状态显示.UI
{
    public partial class SuckerJamChartForm : Form
    {
        private static readonly Lazy<SuckerJamChartForm> _instance = new Lazy<SuckerJamChartForm>(() => new SuckerJamChartForm());
        public static SuckerJamChartForm Instance => _instance.Value;

        private readonly SuckerJamChart _suckerJamChartAll;
        private Dictionary<StatisticsMode, (UIPanel panel, SuckerJamChart chart)> _categoryCharts;

        public SuckerJamChartForm()
        {
            InitializeComponent();

            _suckerJamChartAll = new SuckerJamChart
            {
                Dock = DockStyle.Fill
            };
            btn_search.Click += Btn_search_Click;
        }

        private void Btn_search_Click(object sender, EventArgs e)
        {
            SuckerJamChartForm_Load(sender, e);
        }

        private void uiTabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            _suckerJamChartAll.Dock = DockStyle.Fill;

            if (uiTabControl1.SelectedIndex <= 0) return;

            var selectedMode = (StatisticsMode)(uiTabControl1.SelectedIndex);

            if (_categoryCharts.TryGetValue(selectedMode, out var chartInfo))
            {
                if (chartInfo.chart == null)
                {
                    var newChart = new SuckerJamChart
                    {
                        Dock = DockStyle.Fill
                    };
                    //var start_time = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00");//DateTime.Now.ToString("yyyy-MM-dd") "2025-07-02"
                    //var end_time = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " 23:59:59");
                    var today = DateTime.Today;
                    var start_time = today;
                    var end_time = today.AddDays(1).AddSeconds(-1);
                    newChart.DisplayCategoryDetails(selectedMode, start_time, end_time, new List<Expression<Func< AlarmInfo, bool>>>());
                    chartInfo.panel.Controls.Add(newChart);

                    _categoryCharts[selectedMode] = (chartInfo.panel, newChart);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SuckerJamChartForm_Load(object sender, EventArgs e)
        {
            //默认查询当天报警信息
            var start_time = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00");//DateTime.Now.ToString("yyyy-MM-dd") 
            var end_time = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " 23:59:59");

            _suckerJamChartAll.LoadInfo(start_time, end_time);
            //_suckerJamChartAll.DisplayCategoryDetails(StatisticsMode.All, startTime, endTime, new List<Expression<Func<AlarmInfo, bool>>>());
            p_all.Controls.Add(_suckerJamChartAll);

            _categoryCharts = new Dictionary<StatisticsMode, (UIPanel, SuckerJamChart)>
            {
                [StatisticsMode.Index] = (p_Index, null),
                [StatisticsMode.InArm] = (p_InArm, null),
                [StatisticsMode.OutArm] = (p_OutArm, null),
                [StatisticsMode.Shuttle] = (p_shuttle, null),
                [StatisticsMode.TrayArm] = (p_trayArm, null)
            };
        }

        private void SuckerJamChartForm_FormClosing(object sender, FormClosingEventArgs e)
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
    }
}