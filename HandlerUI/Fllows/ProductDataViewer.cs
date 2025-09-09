using Ew.Data.Models.TestCategorys;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI.Fllows
{
    public class ProductDataViewer
    {
        public ProductDataViewer() { }

        private DataGridView _dgv;
        private DataTable _cachedDataTable;
        private readonly object _syncLock = new object();

        // 穴位名称映射表
        private readonly string[] _acupointNames = new string[]
        {
            "Aa", "Ba", "Ca", "Da", "Ab", "Bb", "Cb", "Db",
            "Ac", "Bc", "Cc", "Dc", "Ad", "Bd", "Cd", "Dd",
            "Ae", "Be", "Ce", "De", "Af", "Bf", "Cf", "Df",
            "Ag", "Bg", "Cg", "Dg", "Ah", "Bh", "Ch", "Dh"
        };

        public void SetDataGridView(DataGridView dgv)
        {
            _dgv = dgv;
            InitializeDataGridView();
        }

        #region 优化定时器  
        private CancellationTokenSource _cancellationTokenSource;
        private readonly TimeSpan _homeDataInterval = TimeSpan.FromMilliseconds(3000);
        public static bool IsUpdateTestData = false;

        /// <summary>
        ///从良率卡控界面获取
        /// </summary>
        ushort h_连续次品测试臂阀值 = 0;
        /// <summary>
        /// 启动定时器
        /// </summary>
        public void StartTimers()
        {
            try
            {
                _cancellationTokenSource = new CancellationTokenSource();
                CancellationToken token = _cancellationTokenSource.Token;

                Task.Run(() => ExecuteHeartBeatAsync(token), token);
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// 关闭定时器
        /// </summary>
        public void StopTimers()
        {
            try
            {
                _cancellationTokenSource?.Cancel();
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
            }
            catch (Exception ex)
            {
            }
        }

        private async Task ExecuteHeartBeatAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    await UpdateDataAsync();
                }
                catch (Exception ex)
                {
                }

                await Task.Delay(_homeDataInterval, token);
            }
        }
        #endregion

        #region DataGridView 初始化和配置
        /// <summary>
        /// 初始化DataGridView配置
        /// </summary>
        private void InitializeDataGridView()
        {
            if (_dgv == null) return;

            // 启用双缓冲减少闪烁
            typeof(DataGridView).InvokeMember("DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null, _dgv, new object[] { true });

            _dgv.AutoGenerateColumns = false;
            _dgv.RowHeadersVisible = false;
            _dgv.AllowUserToAddRows = false;
            _dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // 清空现有列
            _dgv.Columns.Clear();

            // 添加行标题列
            DataGridViewTextBoxColumn rowTitleCol = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "RowTitle",
                HeaderText = "Socket",
                ReadOnly = true,
                Width = 74,
                Frozen = true // 固定第一列
            };
            _dgv.Columns.Add(rowTitleCol);

            // 添加测试数据列 - 使用TA/TB作为列名
            for (int i = 1; i <= 16; i++)
            {
                DataGridViewTextBoxColumn testCol = new DataGridViewTextBoxColumn
                {
                    DataPropertyName = $"TA/TB_{i}",
                    HeaderText = $"TA/TB", // 统一显示为TA/TB
                    Width = 64,
                    Tag = i // 使用Tag存储列索引
                };
                _dgv.Columns.Add(testCol);
            }

            // 创建初始数据表
            _cachedDataTable = CreateResultDataTable();
            _dgv.DataSource = _cachedDataTable;

            // 应用样式
            ApplySummaryRowStyles();

            // 注册事件
            _dgv.CellFormatting += Dgv_CellFormatting;
        }

        /// <summary>
        /// 应用汇总行样式
        /// </summary>
        private void ApplySummaryRowStyles()
        {
            if (_dgv.RowCount < 35) return;

            for (int i = 32; i < 35; i++)
            {
                if (i < _dgv.RowCount)
                {
                    _dgv.Rows[i].DefaultCellStyle.BackColor = Color.LightGray;
                    _dgv.Rows[i].DefaultCellStyle.Font = new Font(_dgv.Font, FontStyle.Bold);
                }
            }
        }
        #endregion

        #region 数据查询和更新
        /// <summary>
        /// 异步更新数据
        /// </summary>
        private async Task UpdateDataAsync()
        {
            try
            {
                DataTable newData = await Task.Run(() => GetRecent16TestsData());

                // 在UI线程上安全更新数据
                if (_dgv.InvokeRequired)
                {
                    _dgv.Invoke(new Action<DataTable>(SafeUpdateDataGridView), newData);
                }
                else
                {
                    SafeUpdateDataGridView(newData);
                }
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// 安全更新DataGridView数据（避免整体刷新）
        /// </summary>
        private void SafeUpdateDataGridView(DataTable newData)
        {
            if (_dgv == null || newData == null) return;

            try
            {
                // 暂停绘制和选择事件
                _dgv.SuspendLayout();

                // 逐个单元格更新，而不是整体刷新
                for (int row = 0; row < Math.Min(_cachedDataTable.Rows.Count, newData.Rows.Count); row++)
                {
                    for (int col = 0; col < Math.Min(_cachedDataTable.Columns.Count, newData.Columns.Count); col++)
                    {
                        object newValue = newData.Rows[row][col];
                        object currentValue = _cachedDataTable.Rows[row][col];

                        // 只更新有变化的单元格
                        if (!Equals(newValue, currentValue))
                        {
                            _cachedDataTable.Rows[row][col] = newValue;
                        }
                    }
                }

                // 如果有新行需要添加
                if (newData.Rows.Count > _cachedDataTable.Rows.Count)
                {
                    for (int i = _cachedDataTable.Rows.Count; i < newData.Rows.Count; i++)
                    {
                        _cachedDataTable.ImportRow(newData.Rows[i]);
                    }
                }
            }
            finally
            {
                // 恢复绘制
                _dgv.ResumeLayout();
            }
        }

        /// <summary>
        /// 查询最近的16次测试数据
        /// </summary>
        public DataTable GetRecent16TestsData()
        {
            DataTable dt = CreateResultDataTable();

            try
            {
                //using (var db = NewDB())
                //{
                //    // 获取最近的16次测试时间
                //    var recentTestTimes = db.ProductDatas
                //        .Where(p => p.CreatTime != null)
                //        .OrderByDescending(p => p.CreatTime)
                //        .Select(p => p.CreatTime.Value)
                //        .Distinct()
                //        .Take(16)
                //        .ToList();

                //    if (!recentTestTimes.Any()) return dt;

                //    // 20250820-处理汇总 存储每列的汇总数据
                //    var columnSummaries = new Dictionary<int, (double totalIndexTime, int testTimes, int testCount)>();

                //    // 使用并行处理提高数据填充性能
                //    Parallel.For(0, recentTestTimes.Count, i =>
                //    {
                //        DateTime testTime = recentTestTimes[i];
                //        string columnName = $"TA/TB_{i + 1}"; // 使用新的列名格式

                //        // 获取这次测试的所有记录
                //        var testRecords = db.ProductDatas
                //            .Where(p => p.CreatTime == testTime)
                //            .OrderBy(p => p.SitID)
                //            .ToList();

                //        // 20250820-处理汇总
                //        if (!testRecords.Any())
                //        {
                //            return;
                //        }
                //        // 计算当前测试的连续次品计数
                //        int consecutiveDefectCount = CalculateConsecutiveDefectCount(testRecords);

                //        lock (_syncLock)
                //        {
                //            // 填充穴位数据
                //            for (int sitId = 0; sitId < 32; sitId++)
                //            {
                //                var record = testRecords.FirstOrDefault(p => p.SitID == sitId);
                //                if (record != null)
                //                {
                //                    dt.Rows[sitId][columnName] = record.Result == 0 ? "NO" : record.Result.ToString();
                //                }
                //                else
                //                {
                //                    dt.Rows[sitId][columnName] = "NO";
                //                }
                //            }

                //            // 添加汇总数据
                //            //if (testRecords.Any())
                //            //{
                //            //    dt.Rows[32][columnName] = Math.Round(testRecords.Average(p => p.indexTime), 2);
                //            //    dt.Rows[33][columnName] = testRecords.First().TestTimes;
                //            //    dt.Rows[34][columnName] = Math.Round(testRecords.Average(p => p.DurationSec), 2);


                //            // 20250820-处理汇总
                //            // 存储当前列的汇总数据
                //            //double avgIndexTime = testRecords.Average(p => p.indexTime);
                //            //int currentTestTimes = testRecords.First().TestTimes;

                //            //columnSummaries[i] = (avgIndexTime, currentTestTimes, consecutiveDefectCount);

                //            //// 填充当前列的汇总数据
                //            //dt.Rows[32][columnName] = Math.Round(avgIndexTime, 2); // Index时间平均值
                //            //dt.Rows[33][columnName] = currentTestTimes.ToString(); // 测试次数

                //            //// 最后一列显示连续次品计数（分子）和阈值（分母）
                //            //if (i == recentTestTimes.Count - 1)
                //            //{
                //            //    dt.Rows[34][columnName] = $"{consecutiveDefectCount}/{(h_连续次品测试臂阀值 == 0 ? 5 : h_连续次品测试臂阀值)}"; // 假设阈值为5
                //            //}
                //        }
                //    });

                //    //// 计算最后16次的平均值（只针对最后列）
                //    int lastColumnIndex = recentTestTimes.Count - 1;
                //    if (lastColumnIndex >= 0)
                //    {
                //        string lastColumnName = $"TA/TB_{lastColumnIndex + 1}";

                //        // 计算最后16次测试的平均Index时间和平均测试时间
                //        double avgIndexTimeOverall = columnSummaries.Values.Average(x => x.totalIndexTime);
                //        double avgTestTimeOverall = columnSummaries.Values.Average(x => x.testTimes);

                //        // 在最后列的最下两行显示平均值
                //        dt.Rows[32][lastColumnName] = Math.Round(avgIndexTimeOverall, 2);
                //        dt.Rows[33][lastColumnName] = Math.Round(avgIndexTimeOverall, 2);
                //        dt.Rows[34][lastColumnName] = Math.Round(avgTestTimeOverall, 2);
                //    }
                //}
            }
            catch (Exception ex)
            {
            }

            return dt;
        }

        /// <summary>
        /// 计算连续次品数量
        /// </summary>
        private int CalculateConsecutiveDefectCount(List<ProductData> testRecords)
        {
            int maxConsecutive = 0;
            int currentConsecutive = 0;

            foreach (var record in testRecords.OrderBy(p => p.SitID))
            {
                if (record.Result > 1) // Result>1表示次品
                {
                    currentConsecutive++;
                    maxConsecutive = Math.Max(maxConsecutive, currentConsecutive);
                }
                else
                {
                    currentConsecutive = 0;
                }
            }

            return maxConsecutive;
        }

        /// <summary>
        /// 创建结果数据表结构
        /// </summary>
        private DataTable CreateResultDataTable()
        {
            DataTable dt = new DataTable();

            try
            {
                // 添加行标题列
                dt.Columns.Add("RowTitle", typeof(string));

                // 添加16个测试列 - 使用TA/TB_1到TA/TB_16的列名
                for (int i = 1; i <= 16; i++)
                {
                    dt.Columns.Add($"TA/TB_{i}", typeof(string));
                }

                // 添加32个穴位行 - 使用预定义的穴位名称
                for (int sitId = 0; sitId < 32; sitId++)
                {
                    DataRow row = dt.NewRow();
                    row["RowTitle"] = _acupointNames[sitId];
                    dt.Rows.Add(row);
                }
                //20250821
                dt.Rows.Add("Idx(s)");        // 第32行：最后16次平均Index时间
                dt.Rows.Add("Idx1(s)");        // 第33行：最后16次平均Index时间
                dt.Rows.Add("T.Tm(s)");       // 第34行：测试时间

                // 添加汇总行
                //dt.Rows.Add("Idx(s)");        // 第32行：Index时间平均值
                //dt.Rows.Add("T.Tm(s)");       // 第33行：测试次数
                //// 20250820-处理汇总
                //dt.Rows.Add("DefectCnt");     // 第34行：连续次品计数（最后一列专用）
                //dt.Rows.Add("AvgIdx(s)");     // 第35行：最后16次平均Index时间（最后一列专用）
                //dt.Rows.Add("AvgTest(s)");    // 第36行：最后16次平均测试时间（最后一列专用）
            }
            catch (Exception ex)
            {
            }

            return dt;
        }
        #endregion

        #region 单元格格式化
        /// <summary>
        /// 单元格格式化事件处理
        /// </summary>
        private void Dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            try
            {
                DataGridView dgv = (DataGridView)sender;

                // 只处理数据单元格（排除行标题列）
                if (e.ColumnIndex > 0 && e.RowIndex < 32)
                {
                    string value = e.Value?.ToString();

                    // 检查是否为"NO"或数字
                    if (value != "NO" && !string.IsNullOrEmpty(value))
                    {
                        if (int.TryParse(value, out int result))
                        {
                            if (result > 1)
                            {
                                // 设置红色加粗字体
                                e.CellStyle.ForeColor = Color.Red;
                                e.CellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
                            }
                            else if (result == 1)
                            {
                                // 设置绿色字体
                                e.CellStyle.ForeColor = Color.Green;
                            }
                        }
                    }
                    else if (value == "NO")
                    {
                        // 设置灰色加粗字体
                        e.CellStyle.ForeColor = Color.White;
                        e.CellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }
        #endregion
    }
}
