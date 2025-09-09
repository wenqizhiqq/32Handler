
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

namespace HandlerUI.状态显示.UI
{
    public partial class JamData_Form : Form
    {
        private static readonly Lazy<JamData_Form> _instance = new Lazy<JamData_Form>(() => new JamData_Form());
        public static JamData_Form Instance => _instance.Value;

        DataGridViewHelpers dataGridViewHelpers = new DataGridViewHelpers(); 
        private ProductQueryParams _queryParams = new ProductQueryParams();
        CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        // New_TestData new_TestData = null;
        // static New_TestData new_TestData = new New_TestData();
        public JamData_Form()
        {
            InitializeComponent();

 
            var today = DateTime.Today;
            dt_start_time.Value = today;
            dt_end_time.Value = today.AddDays(1).AddSeconds(-1);

            //InitializeDataGridView(data_jamstaitistics);
            //InitializeDataGridView(data_alarm);
            dataGridViewHelpers.InitializeDataGrid(data_jamstaitistics);
            dataGridViewHelpers.InitializeDataGrid(data_alarm);
            this.DoubleBuffered = true;
            isEnableCombox = true;
        }
         
        private void InitializePager()
        {
            pagerControl1.PageChanged += (s, e) => LoadData();
        }

        int cmbIndex = 0;
        List<Dictionary<string, object>> dataJamList = new List<Dictionary<string, object>>();
        string sheetName = "告警数据";
        public void LoadData()
        {
            dataJamList.Clear();
            //try
            //{
            //    // 构建查询条件
            //    var conditionsAlarmInfo = new List<Expression<Func< AlarmInfo, bool>>>();

            //    if (uicheck_lotid.Checked)
            //    {
            //        string lotId = InitializeManager.Instance.productInfo.LotID;// CoreWork.Instance.m_var.GetCValue("LotID");
            //        conditionsAlarmInfo.Add(p => p.LotId.Contains(lotId));
            //    }

            //    if (!string.IsNullOrEmpty(txt_keyword.Text))
            //    {
            //        conditionsAlarmInfo.Add(p => p.LotId.Contains(txt_keyword.Text) || p.Code.Contains(txt_keyword.Text) || p.Message.Contains(txt_keyword.Text));
            //    }

            //    dt_start_time.Value = Convert.ToDateTime(dt_start_time.Value.ToString("yyyy-MM-dd" + " 00:00:00"));
            //    dt_end_time.Value = Convert.ToDateTime(dt_end_time.Value.ToString("yyyy-MM-dd" + " 23:59:59"));

            //    //PagedResult<MvcSolution.Data.AlarmInfo> currentPagedResult;

            //    ////统计数据查询
            //    //int cmbIndex = cmb_jam.SelectedIndex;
            //    //List<AlarmStats> alarmStats = new List<AlarmStats>();
            //    switch (cmbIndex)
            //    {
            //        case 1:
            //            data_alarm.Visible = false;
            //            data_jamstaitistics.Visible = true;
            //            tableLayoutPanel1.RowStyles[2].SizeType = SizeType.Absolute;
            //            tableLayoutPanel1.RowStyles[2].Height = 0;
            //            var statsByLot = AlarmInfoService.Instance.GetAlarmStatsByGroup(
            //               conditionsAlarmInfo,
            //               dt_start_time.Value,
            //               dt_end_time.Value,
            //               StatisticsMode.ByBatch);
            //            if (statsByLot != null)
            //            {
            //                for (int i = 0; i < statsByLot.Count; i++)
            //                {
            //                    statsByLot[i].Index = (pagerControl1.CurrentPage - 1) * pagerControl1.PageSize + i + 1;
            //                    statsByLot[i].Percent = (Math.Round(Convert.ToDouble(statsByLot[i].JamCount) / Convert.ToDouble(statsByLot[i].TotalCount), 4) * 100).ToString("F2");

            //                    dataJamList.Add(new Dictionary<string, object>
            //                    {
            //                        { "序号",statsByLot[i].Index },
            //                        //{ "Code", statsByLot[i].Code},
            //                        //{ "Message", statsByLot[i].Message},
            //                        { "LotID", statsByLot[i].Area },
            //                        { "JamCount", statsByLot[i].JamCount },
            //                        { "TotalCount", statsByLot[i].TotalCount },
            //                        { "FirstOccurrence",  statsByLot[i].FirstOccurrence.ToString("yyyy-MM-dd HH:mm:ss") ?? "" },
            //                        { "LastOccurrence",statsByLot[i]. LastOccurrence.ToString("yyyy-MM-dd HH:mm:ss") ?? "" }
            //                    });
            //                }
            //            }
            //            data_jamstaitistics.DataSource = statsByLot;
            //            break;
            //        case 2:
            //            data_alarm.Visible = false;
            //            data_jamstaitistics.Visible = true;
            //            tableLayoutPanel1.RowStyles[2].SizeType = SizeType.Absolute;
            //            tableLayoutPanel1.RowStyles[2].Height = 0;
            //            var cumulative = AlarmInfoService.Instance.GetAlarmStatsByGroup(
            //               conditionsAlarmInfo,
            //               dt_start_time.Value,
            //               dt_end_time.Value,
            //               StatisticsMode.Cumulative);
            //            if (cumulative != null)
            //            {
            //                for (int i = 0; i < cumulative.Count; i++)
            //                {
            //                    cumulative[i].Index = (pagerControl1.CurrentPage - 1) * pagerControl1.PageSize + i + 1;
            //                    cumulative[i].Percent = (Math.Round(Convert.ToDouble(cumulative[i].JamCount) / Convert.ToDouble(cumulative[i].TotalCount), 4) * 100).ToString("F2");
            //                    dataJamList.Add(new Dictionary<string, object>
            //                    {
            //                        { "序号",cumulative[i].Index },
            //                        //{ "Code", cumulative[i].Code},
            //                        //{ "Message", cumulative[i].Message},
            //                        { "Area", cumulative[i].Area },
            //                        { "JamCount", cumulative[i].JamCount },
            //                        { "TotalCount", cumulative[i].TotalCount },
            //                        { "FirstOccurrence",  cumulative[i].FirstOccurrence.ToString("yyyy-MM-dd HH:mm:ss") ?? "" },
            //                        { "LastOccurrence",cumulative[i]. LastOccurrence.ToString("yyyy-MM-dd HH:mm:ss") ?? "" }
            //                    });
            //                }
            //            }
            //            data_jamstaitistics.DataSource = cumulative;
            //            break;
            //        case 3:
            //            data_alarm.Visible = false;
            //            data_jamstaitistics.Visible = true;
            //            tableLayoutPanel1.RowStyles[2].SizeType = SizeType.Absolute;
            //            tableLayoutPanel1.RowStyles[2].Height = 0;
            //            var sinceStartup = AlarmInfoService.Instance.GetAlarmStatsByGroup(
            //               conditionsAlarmInfo,
            //               dt_start_time.Value,
            //               dt_end_time.Value,
            //               StatisticsMode.SinceStartup);
            //            if (sinceStartup != null)
            //            {
            //                for (int i = 0; i < sinceStartup.Count; i++)
            //                {
            //                    sinceStartup[i].Index = (pagerControl1.CurrentPage - 1) * pagerControl1.PageSize + i + 1;
            //                    sinceStartup[i].Percent = (Math.Round(Convert.ToDouble(sinceStartup[i].JamCount) / Convert.ToDouble(sinceStartup[i].TotalCount), 4) * 100).ToString("F2");
            //                    dataJamList.Add(new Dictionary<string, object>
            //                    {
            //                        { "序号",sinceStartup[i].Index },
            //                        //{ "Code", sinceStartup[i].Code},
            //                        //{ "Message", sinceStartup[i].Message},
            //                        { "Area", sinceStartup[i].Area },
            //                        { "JamCount", sinceStartup[i].JamCount },
            //                        { "TotalCount", sinceStartup[i].TotalCount },
            //                        { "FirstOccurrence",  sinceStartup[i].FirstOccurrence.ToString("yyyy-MM-dd HH:mm:ss") ?? "" },
            //                        { "LastOccurrence",sinceStartup[i]. LastOccurrence.ToString("yyyy-MM-dd HH:mm:ss") ?? "" }
            //                    });
            //                }
            //            }
            //            data_jamstaitistics.DataSource = sinceStartup;
            //            break;
            //        case 4:
            //            data_alarm.Visible = false;
            //            data_jamstaitistics.Visible = true;
            //            tableLayoutPanel1.RowStyles[2].SizeType = SizeType.Absolute;
            //            tableLayoutPanel1.RowStyles[2].Height = 0;
            //            var statsByModule = AlarmInfoService.Instance.GetAlarmStatsByGroup(
            //               conditionsAlarmInfo,
            //               dt_start_time.Value,
            //               dt_end_time.Value,
            //             StatisticsMode.ModModlule);
            //            if (statsByModule != null)
            //            {
            //                for (int i = 0; i < statsByModule.Count; i++)
            //                {
            //                    statsByModule[i].Index = (pagerControl1.CurrentPage - 1) * pagerControl1.PageSize + i + 1;
            //                    statsByModule[i].Percent = (Math.Round(Convert.ToDouble(statsByModule[i].JamCount) / Convert.ToDouble(statsByModule[i].TotalCount), 4) * 100).ToString("F2");
            //                    dataJamList.Add(new Dictionary<string, object>
            //                    {
            //                        { "序号",statsByModule[i].Index },
            //                        //{ "Code", statsByModule[i].Code},
            //                        //{ "Message", statsByModule[i].Message},
            //                        { "Area", statsByModule[i].Area },
            //                        { "JamCount", statsByModule[i].JamCount },
            //                        { "TotalCount", statsByModule[i].TotalCount },
            //                        { "FirstOccurrence",  statsByModule[i].FirstOccurrence.ToString("yyyy-MM-dd HH:mm:ss") ?? "" },
            //                        { "LastOccurrence",statsByModule[i]. LastOccurrence.ToString("yyyy-MM-dd HH:mm:ss") ?? "" }
            //                    });
            //                }
            //            }
            //            data_jamstaitistics.DataSource = statsByModule;
            //            break;
            //        default:
            //            data_alarm.Visible = true;
            //            data_jamstaitistics.Visible = false;
            //            tableLayoutPanel1.RowStyles[2].SizeType = SizeType.Absolute;
            //            tableLayoutPanel1.RowStyles[2].Height = 58;
            //            List<Alarm_Info> data_List = new List<Alarm_Info>();
            //            var alarmResult = AlarmInfoService.Instance.GetData(conditionsAlarmInfo, dt_start_time.Value, dt_end_time.Value, pagerControl1);
            //            if (alarmResult != null)
            //            {
            //                //for (int i = 0; i < alarmResult.Items.Count; i++)
            //                //{
            //                //    alarmResult.Items[i].Index = (pagerControl1.CurrentPage - 1) * pagerControl1.PageSize + i + 1;
            //                //    alarmResult.Items[i].StartTime = alarmResult.Items[i].StartTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
            //                //          alarmResult.Items[i].EndTime = alarmResult.Items[i].EndTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
            //                //}
            //                for (int i = 0; i < alarmResult.Items.Count; i++)
            //                {
            //                    data_List.Add(new Alarm_Info()
            //                    {
            //                        OperatorId = alarmResult.Items[i].OperatorId,
            //                        RecOver= alarmResult.Items[i].RecOver,
            //                        Tag = alarmResult.Items[i].Tag,
            //                        ModModlule = alarmResult.Items[i].ModModlule,
            //                        Code = alarmResult.Items[i].Code,
            //                        Message = alarmResult.Items[i].Message,
            //                        Duration = alarmResult.Items[i].Duration,
            //                        LotId = alarmResult.Items[i].LotId,
            //                        Index = (pagerControl1.CurrentPage - 1) * pagerControl1.PageSize + i + 1,
            //                        StartTime = alarmResult.Items[i].StartTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
            //                        EndTime = alarmResult.Items[i].EndTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
            //                    });
            //                }
            //            }
            //            data_alarm.DataSource = data_List;// alarmResult.Items;
            //            pagerControl1.TotalPages = alarmResult.TotalPages;
            //            pagerControl1.TotalCount = alarmResult.TotalCount; // 设置总条数
            //            break;
            //    } 
            //}
            //catch (Exception ex)
            //{
            //    //LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"加载数据失败：{MethodBase.GetCurrentMethod().Name}{ex.Message}{ex.StackTrace}");
            //}
        }


        private void btn_search_Click(object sender, EventArgs e)
        {
            //OperationHelper.WriteOperationLog(this, "报警记录查找");
            pagerControl1.CurrentPage = 1;
            LoadData();
        }



        private void RecordData_Form_Load(object sender, EventArgs e)
        {
            this.BackColor = SystemColors.Control;
            isEnableCombox = false;
        }

        public void LoadInfo()
        {
            try
            {
                InitializePager();
            }
            catch (Exception ex)
            {
                 
            }
        }

        HashSet<object> dictSet = new HashSet<object>();
        int selectedIndex = 0;
        private void uiTabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            btn_search_Click(sender, e);
        }

        private void txt_sites_KeyPress(object sender, KeyPressEventArgs e)
        {
            // 仅允许数字和退格键
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void txt_sites_TextChanged(object sender, EventArgs e)
        {
            // 移除任何非数字字符（防止粘贴非法字符）
            TextBox textBox = sender as TextBox;
            if (textBox != null)
            {
                string newText = new string(textBox.Text.Where(char.IsDigit).ToArray());
                if (textBox.Text != newText)
                {
                    textBox.Text = newText;
                    textBox.SelectionStart = textBox.Text.Length; // 光标移到末尾
                }
            }
        }


        #region 异步处理
        private async void btnExport_Click(object sender, EventArgs e)
        {
            //OperationHelper.WriteOperationLog(this, "报警日志记录导出");
            //btnExport.Enabled = false; // 禁用按钮防止重复点击
            //var loadingIndicator = new LoadingForm("正在导出数据...");

            //// 绑定取消按钮事件
            //loadingIndicator.CancelRequested += (s, args) =>
            //{
            //    cancellationTokenSource.Cancel();
            //};

            //loadingIndicator.Show(this);

            //try
            //{
            //    var saveFileDialog = new SaveFileDialog
            //    {
            //        Filter = "Excel 文件 (*.xlsx)|*.xlsx",
            //        Title = "选择导出路径",
            //        FileName = $"{sheetName}.xlsx",
            //        OverwritePrompt = true,
            //        InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            //    };

            //    if (saveFileDialog.ShowDialog() != DialogResult.OK)
            //    {
            //        return;
            //    }

            //    // 使用Task.Run将耗时操作放到线程池
            //    await Task.Run(() =>
            //    {
            //        var dataList = new List<Dictionary<string, object>>();
            //        if (data_alarm.Visible == true)
            //        {
            //            ExportAlarmData(ref dataList, loadingIndicator);
            //        }
            //        else if (data_jamstaitistics.Visible == true)
            //        {
            //            dataList = dataJamList;
            //        }
                     
            //        // 在后台线程执行Excel导出
            //        if (dataList != null && dataList.Count > 0)
            //        {
            //            NPOIExcelHelper.Instance.WriteExcel(saveFileDialog.FileName, dataList, sheetName);

            //            UIMessageBox.ShowSuccess($"导出成功！文件已保存到：{saveFileDialog.FileName}");
            //        }
            //        else
            //        {
            //            UIMessageBox.ShowError("数据不能为空!");
            //        }

            //    });

            //}
            //catch (Exception ex)
            //{
            //    LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"导出失败：{MethodBase.GetCurrentMethod().Name}{ex.Message}{ex.StackTrace}");
            //}
            //finally
            //{
            //    loadingIndicator.Close();
            //    btnExport.Enabled = true;
            //}
        }

        ///// <summary>
        /////提取告警数据导出逻辑
        ///// </summary>
        ///// <param name="dataList"></param>
        ///// <param name="progressForm"></param>
        //private void ExportAlarmData(ref List<Dictionary<string, object>> dataList, LoadingForm progressForm)
        //{
        //    try
        //    {
        //        var conditions = new List<Expression<Func< AlarmInfo, bool>>>();

        //        if (!string.IsNullOrEmpty(txt_keyword.Text))
        //        {
        //            conditions.Add(p => p.LotId.Contains(txt_keyword.Text) ||
        //                              p.Code.Contains(txt_keyword.Text) ||
        //                              p.Message.Contains(txt_keyword.Text));
        //        }

        //        var pager = new PagerControl { PageSize = int.MaxValue, CurrentPage = 1 };
        //        var alarmResult = AlarmInfoService.Instance.GetData(
        //            conditions,
        //            dt_start_time.Value,
        //            dt_end_time.Value,
        //            pager
        //        );

        //        if (alarmResult.Items.Count == 0)
        //        {
        //            throw new Exception("没有告警数据可导出！");
        //        }
        //        int totalItems = alarmResult.Items.Count;
        //        for (int i = 0; i < alarmResult.Items.Count; i++)
        //        {
        //            cancellationTokenSource.Token.ThrowIfCancellationRequested();

        //            var item = alarmResult.Items[i];
        //            dataList.Add(new Dictionary<string, object>
        //        {
        //            { "序号", i+1 },
        //            //{ "Index", item.Index },
        //            { "LotId", item.LotId },
        //            { "ModModlule", item.ModModlule },
        //            { "Code", item.Code },
        //            { "Message", item.Message },
        //            { "StartTime", item.StartTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "" },
        //            { "EndTime", item.EndTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "" },
        //            { "Duration", item.Duration }
        //        });
                     
        //            progressForm.UpdateProgress(i + 1, totalItems);
        //            Task.Delay(1); // 添加微小延迟让UI有机会更新
        //        }
        //    }
        //    catch (Exception ex)
        //    { 
        //    }

        //}

        #endregion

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


        NewJamData_Form jamData_Form;
        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (jamData_Form == null)
            {
                jamData_Form = new NewJamData_Form();
            }
            jamData_Form.LoadData();
            jamData_Form.Show();
            this.Hide();
        }

        bool isEnableCombox = false;
        private void cmb_jam_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isEnableCombox)
            {
                return;
            }
            //统计数据查询
            cmbIndex = cmb_jam.SelectedIndex;
            sheetName = cmb_jam.Text;
        }
    }


}