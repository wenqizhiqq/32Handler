
using Ew.Data.Enums;
using Ew.Data.Models.Models; 
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace HandlerUI.状态显示.Control
{
    public partial class SuckerJamChart : UserControl
    {
        private const float DefaultColumnWidth = 0.8f;
        private const float CombinedViewColumnWidth = 0.6f;
        private const float DetailedViewColumnWidth = 0.5f;

        public float CombinedViewColumnWidthSetting { get; set; } = CombinedViewColumnWidth;
        public float DetailedViewColumnWidthSetting { get; set; } = DetailedViewColumnWidth;

        // 定义模组分组配置
        private static readonly Dictionary<StatisticsMode, (string DisplayName, string[] Groups, Color Color)> ModuleGroups =
            new Dictionary<StatisticsMode, (string, string[], Color)>
        {
            { StatisticsMode.Index, ("Index", new[] { "前压头模组", "后压头模组" }, Color.SteelBlue) },
            { StatisticsMode.InArm, ("InArm", new[] { "左上料模组" }, Color.Orange) },
            { StatisticsMode.OutArm, ("OutArm", new[] { "右下料模组" }, Color.Green) },
            { StatisticsMode.Shuttle, ("Shuttle", new[] { "左前中转模组", "左后中转模组", "右前中转模组", "右后中转模组" }, Color.Purple) },
            { StatisticsMode.TrayArm, ("TrayArm", new[] {
                "进料仓Z轴模组", "进料仓Y轴模组",
                "进空盘仓Z轴模组", "进空盘仓Y轴模组",
                "出空盘仓Z轴模组", "出空盘仓Y轴模组",
                "OK料仓Z轴模组", "OK料仓Y轴模组",
                "NG1料仓Z轴模组", "NG1料仓Y轴模组",
                "NG2料仓Z轴模组", "NG2料仓Y轴模组"
            }, Color.Red)},
            { StatisticsMode.All, ("All", new[] {
                "前压头模组", "后压头模组",
                "左上料模组", "右下料模组",
                "左前中转模组", "左后中转模组", "右前中转模组", "右后中转模组",
                "进料仓Z轴模组", "进料仓Y轴模组",
                "进空盘仓Z轴模组", "进空盘仓Y轴模组",
                "出空盘仓Z轴模组", "出空盘仓Y轴模组",
                "OK料仓Z轴模组", "OK料仓Y轴模组",
                "NG1料仓Z轴模组", "NG1料仓Y轴模组",
                "NG2料仓Z轴模组", "NG2料仓Y轴模组"
            }, Color.Gray)}
        };

        public SuckerJamChart()
        {
            InitializeComponent();
            InitializeChart();
        }

        public void LoadInfo(DateTime dt_start_time, DateTime dt_end_time)
        {
            try
            {
                var conditionsAlarmInfo = new List<Expression<Func<AlarmInfo, bool>>>();
                // 默认显示合并后的分类图表
                DisplayCombinedCategoriesChart(dt_start_time, dt_end_time, conditionsAlarmInfo);
            }
            catch (Exception ex)
            {
            }
        }

        private ToolTip _chartToolTip;
        private Chart chart1;

        private void InitializeChart()
        {
            // 初始化Chart基础设置
            chart1 = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BackSecondaryColor = Color.FromArgb(240, 240, 240),
                BackGradientStyle = GradientStyle.TopBottom,
                BorderlineColor = Color.LightGray,
                BorderlineDashStyle = ChartDashStyle.Solid,
                BorderlineWidth = 1
            };

            // 初始化ToolTip
            _chartToolTip = new ToolTip()
            {
                AutoPopDelay = 3000,
                InitialDelay = 300,
                ReshowDelay = 200,
                ToolTipTitle = "报警统计",
                BackColor = Color.WhiteSmoke,
                ForeColor = Color.DarkBlue
            };

            // 配置图例
            var legend = new Legend
            {
                Docking = Docking.Top,
                Alignment = StringAlignment.Center,
                Font = new Font("Microsoft YaHei", 9.5f),
                BackColor = Color.Transparent,
                ShadowOffset = 2
            };
            chart1.Legends.Add(legend);

            // 添加鼠标悬停事件
            chart1.MouseMove += Chart_MouseMove;

            // 添加图表区域
            var chartArea = new ChartArea("MainArea")
            {
                ShadowOffset = 1,
                BackColor = Color.WhiteSmoke
            };
            chart1.ChartAreas.Add(chartArea);

            /* 轴配置保持不变... */

            // 启用抗锯齿
            chart1.AntiAliasing = AntiAliasingStyles.All;
            p_all.Controls.Add(chart1);
        }

        /// <summary>
        /// 显示分类详情图表
        /// </summary>
        public void DisplayCategoryDetails(StatisticsMode mode, DateTime startTime, DateTime endTime,
            List<Expression<Func< AlarmInfo, bool>>> conditions)
        {
            try
            {
                // 获取分组配置
                if (!ModuleGroups.TryGetValue(mode, out var groupInfo))
                {
                    MessageBox.Show($"无效的统计模式: {mode}", "配置错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 获取实时数据
                var data = GetModuleStatistics(mode, startTime, endTime, conditions);
                int categoryTotal = data.Sum(x => x.JamCount);

                // 清除现有图表元素
                chart1.Series.Clear();
                chart1.ChartAreas.Clear();
                chart1.Titles.Clear();
                chart1.Annotations.Clear();

                // 创建图表区域
                var chartArea = CreateChartArea("模组名称", "报警数量");
                chart1.ChartAreas.Add(chartArea);

                // 添加标题（带总计数）
                string titleText = $"{groupInfo.DisplayName}详细统计 (总计: {categoryTotal})";
                chart1.Titles.Add(new Title(titleText, Docking.Top,
                    new Font("Microsoft YaHei", 12, FontStyle.Bold), groupInfo.Color));

                // 创建数据系列
                var seriesType = groupInfo.Groups.Length > 10 ? SeriesChartType.Bar : SeriesChartType.Column;
                var series = new Series
                {
                    CustomProperties = $"PointWidth={DetailedViewColumnWidthSetting}",
                    Name = groupInfo.DisplayName,
                    ChartType = seriesType,
                    Color = groupInfo.Color,
                    IsValueShownAsLabel = true,
                    LabelFormat = "N0",
                    Font = new Font("Microsoft YaHei", 9, FontStyle.Bold),
                    ChartArea = chartArea.Name,
                    Tag = mode,

                    // 新增属性：值为0时不显示标签
                    SmartLabelStyle = {
                        Enabled = true,
                        CalloutLineColor = Color.Transparent,
                        MinMovingDistance = 5
            }
                };

                // 准备数据点 - 确保所有组都有条目
                var dataPoints = groupInfo.Groups
                    .Select(group => new {
                        Module = group,
                        Count = data.FirstOrDefault(x => x.Area.Replace("报警", "").Trim() == group)?.JamCount ?? 0
                    })
                    .OrderByDescending(x => x.Count)
                    .ToList();

                foreach (var item in dataPoints)
                {
                    if (item.Count <= 0) continue;

                    var point = new DataPoint
                    {
                        AxisLabel = item.Module,
                        YValues = new[] { (double)item.Count },
                        Color = item.Count > 0 ? groupInfo.Color : Color.LightGray,
                        LabelToolTip = $"{item.Module}: {item.Count}次",

                             // 设置标签显示条件
                    Label = item.Count > 0 ? item.Count.ToString("N0") : string.Empty
                    };

                    if (item.Count == dataPoints.Max(x => x.Count) && item.Count > 0)
                    {
                        point.Color = Color.Crimson;
                        point.Font = new Font("Microsoft YaHei", 10, FontStyle.Bold);
                    }

                    series.Points.Add(point);
                }

                chart1.Series.Add(series);

                // 自动调整Y轴范围
                if (dataPoints.Any(x => x.Count > 0))
                {
                    chart1.ChartAreas[0].AxisY.Maximum = dataPoints.Max(x => x.Count) * 1.2;
                }
            }
            catch (Exception ex)
            { 
            }
        }

        /// <summary>
        /// 获取指定模组的统计数据
        /// </summary>
        private List<AlarmStats> GetModuleStatistics(StatisticsMode mode, DateTime startTime, DateTime endTime,
            List<Expression<Func< AlarmInfo, bool>>> conditions)
        {
            return null;
            //return AlarmInfoService.Instance.GetAlarmStatsByGroup(
            //    conditions, startTime, endTime, mode);
        }

        /// <summary>
        /// 显示合并后的分类图表
        /// </summary>
        public void DisplayCombinedCategoriesChart(DateTime startTime, DateTime endTime,
            List<Expression<Func< AlarmInfo, bool>>> conditions)
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.Titles.Clear();
            chart1.Annotations.Clear();

            // 创建新的图表区域
            var chartArea = CreateChartArea("模组分类", "报警数量");
            chart1.ChartAreas.Add(chartArea);

            chart1.Titles.Add(new Title("各模组分类报警统计", Docking.Top,
                new Font("Microsoft YaHei", 12, FontStyle.Bold), Color.Black));

            // 为每个分类创建一个独立的系列
            foreach (var mode in new[] {
                StatisticsMode.Index,
                StatisticsMode.InArm,
                StatisticsMode.OutArm,
                StatisticsMode.Shuttle,
                StatisticsMode.TrayArm
            })
            {
                if (!ModuleGroups.TryGetValue(mode, out var groupInfo))
                    continue;

                // 实时查询数据
                var data = GetModuleStatistics(mode, startTime, endTime, conditions);
                int count = data.Sum(x => x.JamCount);

                var series = new Series(groupInfo.DisplayName)
                {
                    ChartType = SeriesChartType.Column,
                    IsValueShownAsLabel = true,
                    LabelFormat = "{0}",
                    Color = groupInfo.Color,
                    LegendText = groupInfo.DisplayName,
                    Tag = mode,
                    ChartArea = chartArea.Name
                };

                series.Points.AddXY(groupInfo.DisplayName, count);
                chart1.Series.Add(series);
            }
        }

        #region 辅助方法和事件处理

        private ChartArea CreateChartArea(string xTitle, string yTitle)
        {
            var chartArea = new ChartArea();
            chartArea.AxisX.Title = xTitle;
            chartArea.AxisY.Title = yTitle;
            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.LabelAutoFitStyle = LabelAutoFitStyles.LabelsAngleStep30;
            return chartArea;
        }

        private void Chart_MouseMove(object sender, MouseEventArgs e)
        {
            var hitTest = chart1.HitTest(e.X, e.Y);

            if (hitTest?.ChartElementType == ChartElementType.DataPoint)
            {
                var point = hitTest.Series.Points[hitTest.PointIndex];
                string tooltip = GenerateTooltipText(hitTest.Series, point);
                _chartToolTip.SetToolTip(chart1, tooltip);
            }
            else
            {
                _chartToolTip.RemoveAll();
            }
        }

        private string GenerateTooltipText(Series series, DataPoint point)
        {
            if (series.Tag is StatisticsMode mode && ModuleGroups.TryGetValue(mode, out var groupInfo))
            {
                if (series.Points.Count > 1) // 详细视图
                {
                    string moduleName = point.AxisLabel;
                    int count = (int)point.YValues[0];
                    return $"模块: {moduleName}\n报警次数: {count}\n分类: {groupInfo.DisplayName}";
                }
                else // 合并视图
                {
                    int count = (int)point.YValues[0];
                    return $"分类: {groupInfo.DisplayName}\n总报警次数: {count}\n包含模块: {string.Join(", ", groupInfo.Groups)}";
                }
            }
            return string.Empty;
        }

        #endregion
    }
}