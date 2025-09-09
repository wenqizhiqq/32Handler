
using Ew.Data.Models.TestCategorys;
using EW.Hanlder.Common.TrayMatrixs;
using HandlerUI.状态显示.Control;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.TextFormatting; 

namespace HandlerUI.状态显示.UI
{
    public partial class TestCategoryTotal : Form
    {
        private static readonly Lazy<TestCategoryTotal> _instance = new Lazy<TestCategoryTotal>(() => new TestCategoryTotal());
        public static TestCategoryTotal Instance => _instance.Value;

        List<SitBinSummary> statistics = new List<SitBinSummary>();
        DateTime dt_start_time, dt_end_time;
        private static readonly BindingFlags CommonBindingFlags = BindingFlags.Public | BindingFlags.NonPublic |
                                                      BindingFlags.Instance | BindingFlags.Static;

        private static readonly IReadOnlyList<FieldInfo> LabelFieldsCache = typeof(BinCategoryLable)
            .GetFields(CommonBindingFlags)
            .Where(f => f.Name.StartsWith("lb_b") && f.FieldType == typeof(UILabel))
            .ToList().AsReadOnly();


        public TestCategoryTotal()
        {
            InitializeComponent();
            this.DoubleBuffered = true; // 启用双缓冲减少闪烁
            tab_all.SuspendLayout(); 
            var today = DateTime.Today;
              dt_start_time = today;
              dt_end_time = today.AddDays(1).AddSeconds(-1);
        }

        #region Timer Implementation
        object locObj = new object();
        private CancellationTokenSource _cancellationTokenSource;
        private readonly TimeSpan _HomeDataInterval = TimeSpan.FromMilliseconds(2000);

        private void StartTimers()
        {
            try
            {
                _cancellationTokenSource = new CancellationTokenSource();
                CancellationToken token = _cancellationTokenSource.Token;

                Task.Run(() => ExecuteHeartBeatAsync(token), token);
            }
            catch (Exception ex)
            {
               // LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"{MethodBase.GetCurrentMethod().Name}{ex.Message}{ex.StackTrace}");
            }
        }

        private void StopTimers()
        {
            _cancellationTokenSource?.Cancel();
        }

        private async Task ExecuteHeartBeatAsync(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        lock (locObj)
                        {
                            statistics.Clear();
                             //数据源
                            //statistics = ProductDataService.Instance.GetSitBinStatistics(dt_start_time, dt_end_time, InitializeManager.Instance.productInfo.LotID);
 
                            ProcessTabControls();
                        }
                    }
                    catch (Exception ex)
                    {
                      //  LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"ExecuteHeartBeatAsync异常：{MethodBase.GetCurrentMethod().Name}{ex.Message}{ex.StackTrace}");
                        // 可选：短暂延迟后继续，避免高频报错
                        await Task.Delay(1000, token);
                    }

                   
                    await Task.Delay(_HomeDataInterval, token);
                }
            }
            catch (Exception ex)
            {
              //  LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"{MethodBase.GetCurrentMethod().Name}{ex.Message}{ex.StackTrace}");
            }
        }
        #endregion

        public void ProcessTabControls()
        {


            try
            {
                if (tab_all == null || tab_all.IsDisposed) return;
                tab_all.SuspendLayout();

                var targetControls = tab_all.Controls.OfType<System.Windows.Forms.Control>()
                    .Where(c => c is BinCategoryLable && !c.IsDisposed)
                    .OrderBy(c => c.TabIndex)
                    .ToList();

                // 添加空集合检查
                if (targetControls.Count == 0)
                {
                    return;
                }

                // 检查第一个控件是否有效
                if (targetControls[0].IsDisposed || !targetControls[0].IsHandleCreated)
                {
                    return;
                }

                for (int i = 0; i < targetControls.Count; i++)
                {
                    // 添加每个控件的状态检查
                    if (targetControls[i].IsDisposed || !targetControls[i].IsHandleCreated)
                    {
                        continue;
                    }

                    ProcessControl(targetControls[i], new GridPosition(i / targetControls.Count, i % targetControls.Count), i);
                }
            }
            catch (Exception ex)
            {
               // LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"{MethodBase.GetCurrentMethod().Name}{ex.Message}{ex.StackTrace}");
            }
            finally
            {
                tab_all.ResumeLayout(true);
            }
        }
         
        private void ProcessControl(System.Windows.Forms.Control control, GridPosition position, int rowIndex)
        {
            try
            {
                if (!(control is BinCategoryLable binLable))
                {
                    return;
                }
                ProcessBinLable(binLable, position, rowIndex);
            }
            catch (Exception ex)
            {
              //  LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"{MethodBase.GetCurrentMethod().Name}{ex.Message}{ex.StackTrace}");
            }

        }

        public void LoadInfo()
        {
            StartTimers();
        }
         

        #region 数据处理和标签更新
 

        object lockObject = new object();
        private void ProcessBinLable(BinCategoryLable binLable, GridPosition pos, int rowIndex)
        {
            try
            {
                lock (lockObject)
                {
                    int binID = 0;
                    Color colorFont = Color.Red;
                    switch (binLable.Name)
                    {
                        case "binCategoryLb_NT":
                            binID = 17;
                            break;
                        case "binCategoryLb_0":
                            binID = 0;
                            break;
                        case "binCategoryLb_1":
                            binID = 1;
                            break;
                        case "binCategoryLb_2":
                            binID = 2;
                            break;
                        case "binCategoryLb_3":
                            binID = 3;
                            break;
                        case "binCategoryLb_4":
                            binID = 4;
                            break;
                        case "binCategoryLb_5":
                            binID = 5;
                            break;
                        case "binCategoryLb_6":
                            binID = 6;
                            break;
                        case "binCategoryLb_7":
                            binID = 7;
                            break;
                        case "binCategoryLb_8":
                            binID = 8;
                            break;
                        case "binCategoryLb_9":
                            binID = 9;
                            break;
                        case "binCategoryLb_10":
                            binID = 10;
                            break;
                        case "binCategoryLb_11":
                            binID = 11;
                            break;
                        case "binCategoryLb_12":
                            binID = 12;
                            break;
                        case "binCategoryLb_13":
                            binID = 13;
                            break;
                        case "binCategoryLb_14":
                            binID = 14;
                            break;
                        case "binCategoryLb_15":
                            binID = 15;
                            break;
                        case "binCategoryLb_16":
                            binID = 16;
                            break;
                        //case "binCategoryLb_17":
                        //    break;
                        case "binCategoryLb_18":
                            binID = 18;
                            break;
                        case "binCategoryLb_19":
                            binID = 19;
                            break;
                    }

                    try
                    {
                        var colorList = TrayMatrixBinColor.Instance.ColorList;
                        if (colorList != null && colorList.Count > 0)
                        {
                            var colorInfo = colorList.Where(x => Convert.ToUInt16(x.ColorId) == binID).FirstOrDefault();
                            if (colorInfo != null)
                            {
                                colorFont = Color.FromArgb(
                                          colorInfo.FromArgb_A,
                                          colorInfo.FromArgb_R,
                                          colorInfo.FromArgb_G,
                                         colorInfo.FromArgb_B);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                     //   LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"GetStatusColor异常：{MethodBase.GetCurrentMethod().Name}{ex.Message}{ex.StackTrace}");
                    }

                    int totalAllSites = 0; // 用于计算0-31站点的总和

                    // 首先计算0-31站点的总和
                    for (int sitesId = 0; sitesId < 32; sitesId++)
                    {
                        var temp = statistics.FirstOrDefault(x => x.SitID == sitesId&&x.Bin==binID);
                        if (temp != null)
                        {
                            totalAllSites += temp.Count;
                        }
                    }

                    foreach (var field in LabelFieldsCache)
                    {
                        var label = field.GetValue(binLable) as UILabel;
                        if (label == null || label.Tag == null)
                        {
                            Debug.WriteLine($"Skipped: Field {field.Name} is not UILabel or Tag is null");
                            continue;
                        }
                        //  string[] tagVal = Convert.ToString(label.Tag).Split(new char[] { '#'});
                        //int binID =Convert.ToInt32( tagVal[0]);
                        int sitesID = Convert.ToInt32(label.Tag);

                        int displayCount = 0;

                        // 特殊处理站点33，显示总和
                        if (sitesID == 33)
                        {
                            displayCount = totalAllSites;
                        }
                        else
                        {
                            var temp = statistics.FirstOrDefault(x => x.SitID == sitesID && x.Bin == binID);
                            displayCount = temp?.Count ?? 0;
                        }

                        // 安全更新UI显示
                        UpdateLabelText(label, colorFont, displayCount);
                    }
                }
            }
            catch (Exception ex)
            {
               // LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"{MethodBase.GetCurrentMethod().Name}{ex.Message}{ex.StackTrace}");
            }
        }

        // 独立的UI更新方法
        private void UpdateLabelText(UILabel label,Color colorFont, int count)
        {
            try
            {
                Action updateAction = () =>
                {
                    // 只有值变化时才更新UI
                    if (label.Text != count.ToString())
                    {
                        label.ForeColor = colorFont;
                        label.Text = count.ToString();
                        Debug.WriteLine($"Updated {label.Name} (Site {label.Tag}) to {count}");
                    }
                };

                if (label.InvokeRequired)
                {
                    label.BeginInvoke(updateAction);
                }
                else
                {
                    updateAction();
                }
            }
            catch (Exception ex)
            {
               // LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"{MethodBase.GetCurrentMethod().Name}{ex.Message}{ex.StackTrace}");
            }
        }
         
        #endregion

        // 启用双缓冲减少闪烁
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED
                return cp;
            }
        }

        private void TestCategoryTotal_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                StopTimers();
                Hide();
                e.Cancel = true;
            }
            catch (Exception ex)
            {
               // LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"{MethodBase.GetCurrentMethod().Name}{ex.Message}{ex.StackTrace}");
            }
        }

        private void TestCategoryTotal_Load(object sender, EventArgs e)
        {
            tab_all.ResumeLayout(true);
            //LoadInfo();
        }
    }

   

}
