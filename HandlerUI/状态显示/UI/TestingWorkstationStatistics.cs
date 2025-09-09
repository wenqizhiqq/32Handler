
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI.状态显示.UI
{
    public partial class TestingWorkstationStatistics : Form
    {
        private static readonly Lazy<TestingWorkstationStatistics> _instance = new Lazy<TestingWorkstationStatistics>(() => new TestingWorkstationStatistics());
        public static TestingWorkstationStatistics Instance => _instance.Value;

        float total_Rate = 0;//累计
        bool isRatioMode = false;          // 显示模式标志(false=数字模式，true=百分比模式)
        private float currentScale = 1.0f; // 当前缩放比例
        private const float SCALE_STEP = 0.1f; // 每次缩放步长
        private const float MIN_SCALE = 0.5f; // 最小缩放比例
        private const float MAX_SCALE = 2.0f; // 最大缩放比例

        // 跟踪是否显示累计值
        private bool showCumulative = true;

        // 临时存储测试数据，用于切换显示模式
        private Dictionary<string, object[]> currentChannelData = new Dictionary<string, object[]>();

        public TestingWorkstationStatistics()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            pbtn.Text = "";
            //pbtn.Text = "测试工位统计-Site(双击切换数据显示类型，左shift切换temporary值与累计值)";
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;  // 确保只绑定一次 
        }

        #region 窗体事件处理优化

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.PageUp:
                    // ScaleForm(SCALE_STEP);
                    e.Handled = true;
                    break;

                case Keys.PageDown:
                    //  ScaleForm(-SCALE_STEP);
                    e.Handled = true;
                    break;

                case Keys.ShiftKey when e.KeyCode == Keys.ShiftKey && !e.Handled:
                    ToggleValueDisplayMode();  // 只有Shift键切换值显示模式
                    e.Handled = true;
                    break;
            }

        }

        private const int WM_NCLBUTTONDBLCLK = 0x00A3;

        protected override void WndProc(ref Message m)
        {
            // 拦截非客户区双击消息
            if (m.Msg == WM_NCLBUTTONDBLCLK)
            {
                // 直接返回，不处理双击放大
                return;
            }

            base.WndProc(ref m);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            //SetupTitleBarDoubleClick(); 
            this.DoubleClick += (sender, args) => ToggleDisplayMode();
            StartTimers(); // 自动启动定时器
        }

        private void UpdateScaleStatus()
        {
            // 在状态栏或某个标签显示当前缩放比例
            // 例如: lblScale.Text = $"缩放: {currentScale * 100}%";
        }

        private void ToggleDisplayMode()
        {
            isRatioMode = !isRatioMode;
            // 更新标题栏文本
            //pbtn.Text = $"测试工位统计-Site(当前模式: {(isRatioMode ? "百分比" : "数字")})";

            // 立即使用当前数据更新显示
            if (currentChannelData.Count > 0)
            {
                UpdateButtonDisplay(currentChannelData);
            }
        }

        private void ToggleValueDisplayMode()
        {
            isRatioMode = !isRatioMode;
            showCumulative = true;// !showCumulative;
            // 更新标题栏文本
            //pbtn.Text = $"测试工位统计-Site(当前显示: {(showCumulative ? "累计值" : "临时值")})";

            // 立即使用当前数据更新显示
            if (currentChannelData.Count > 0)
            {
                UpdateButtonDisplay(currentChannelData);
            }
        }

        #endregion

        #region 定时器  
        private CancellationTokenSource _cancellationTokenSource;
        private readonly TimeSpan _HomeDataInterval = TimeSpan.FromMilliseconds(1000);
        public static bool isUpdateTestData = false;//是否更新测试统计数据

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

        public void StopTimers()
        {
            try
            {
                _cancellationTokenSource?.Cancel();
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
                    ReadTestData();

                }
                catch (Exception ex)
                {
                    // 可选：短暂延迟后继续，避免高频报错
                    await Task.Delay(1000, token);
                }

                await Task.Delay(_HomeDataInterval, token);
            }
        }
        #endregion

        private void ReadTestData()
        {
            try
            {
                // 1. 从PLC读取测试数据
                var te1Data = new Dictionary<string, object[]>();//
                //var te1Data = ReadPlcData(PLC_LableType.n_TE1_Test_Count, PLC_LableType.n_TE1_Pass_Count,
                //                        PLC_LableType.n_TE1_Fail_Count, PLC_LableType.n_TE1_Pass_Ratio,
                //                        PLC_LableType.n_TE1_Fail_Ratio);

                var te2Data = new Dictionary<string, object[]>();// ReadPlcData(PLC_LableType.n_TE2_Test_Count, PLC_LableType.n_TE2_Pass_Count,
                                                                 //PLC_LableType.n_TE2_Fail_Count, PLC_LableType.n_TE2_Pass_Rio,
                                                                 //PLC_LableType.n_TE2_Fail_Rio);

                // 2. 合并TE1和TE2数据为32通道
                currentChannelData = MergeChannelData(te1Data, te2Data);

                // 3. 更新UI按钮显示
                UpdateButtonDisplay(currentChannelData);
            }
            catch (Exception ex)
            {

            }
        }

        //private Dictionary<string, object[]> ReadPlcData(PLC_LableType testCountLabel, PLC_LableType passCountLabel,
        //                                               PLC_LableType failCountLabel, PLC_LableType passRatioLabel,
        //                                               PLC_LableType failRatioLabel)
        //{
        //    return new Dictionary<string, object[]>
        //    {
        //        ["Test_Count"] = DataConverter.ConvertUshortArrayToObjectArray(
        //            CommunicationManager.Instance.ReadRegister(testCountLabel, FunctionCode.ReadHoldingRegisters, 16)),
        //        ["Pass_Count"] = DataConverter.ConvertUshortArrayToObjectArray(
        //            CommunicationManager.Instance.ReadRegister(passCountLabel, FunctionCode.ReadHoldingRegisters, 16)),
        //        ["Fail_Count"] = DataConverter.ConvertUshortArrayToObjectArray(
        //            CommunicationManager.Instance.ReadRegister(failCountLabel, FunctionCode.ReadHoldingRegisters, 16)),
        //        ["Pass_Ratio"] = DataConverter.FormatFloatArray(
        //            CommunicationManager.Instance.Read_Real_Registers(passRatioLabel, 32), 32),
        //        ["Fail_Ratio"] = DataConverter.FormatFloatArray(
        //            CommunicationManager.Instance.Read_Real_Registers(failRatioLabel, 32), 32)
        //    };
        //}

        private Dictionary<string, object[]> MergeChannelData(Dictionary<string, object[]> te1Data,
                                                            Dictionary<string, object[]> te2Data)
        {
            var mergedData = new Dictionary<string, object[]>();

            foreach (var metric in te1Data.Keys)
            {
                object[] mergedArray = new object[32];
                Array.Copy(te1Data[metric], 0, mergedArray, 0, 16);
                Array.Copy(te2Data[metric], 0, mergedArray, 16, 16);
                mergedData[metric] = mergedArray;
            }

            return mergedData;
        }

        private void UpdateButtonDisplay(Dictionary<string, object[]> channelData)
        {
            if (channelData == null || tab_work == null) return;
            try
            {
                // 获取所有需要更新的按钮并按索引排序
                var buttons = tab_work.Controls
                    .OfType<Sunny.UI.UIButton>()
                    .Where(btn => btn.Tag != null && int.TryParse(btn.Tag.ToString(), out int index) && index >= 0)
                    .OrderBy(btn => int.Parse(btn.Tag.ToString()))
                    .ToList();

                if (buttons.Count == 0) return;

                int[] testCounts = Array.ConvertAll(channelData["Test_Count"], x => Convert.ToInt32(x));
                //  testCounts[0] = 88;

                float[] passRatios = Array.ConvertAll(channelData["Pass_Ratio"], x => Convert.ToSingle(x));
                //  passRatios[0] = 22;

                //var total = CommunicationManager.Instance.ReadRegister(PLC_LableType.n_Fa_Yield, FunctionCode.ReadReal, 1);
                //float n_Fa_Yield = Convert.ToSingle(total);
                //CommunicationManager.Instance.UpdateLabel(lb_total, n_Fa_Yield);

                if (isRatioMode)
                {
                    for (int i = 0; i < Math.Min(buttons.Count, passRatios.Length); i++)
                    {
                        var btn = buttons[i];
                        var count = testCounts[i];
                        var ratio = passRatios[i];

                        //CommunicationManager.Instance.UpdateButton(btn,
                        //    showCumulative ? count : GetTemporaryCount(i),
                        //    showCumulative ? ratio : GetTemporaryRatio(i));
                    }
                }
                else
                {
                    int[] passCounts = Array.ConvertAll(channelData["Pass_Count"], x => Convert.ToInt32(x));
                    //  passCounts[0] = 12;
                    for (int i = 0; i < Math.Min(buttons.Count, passCounts.Length); i++)
                    {
                        var btn = buttons[i];
                        var count = testCounts[i];
                        var passCount = passCounts[i];


                        //CommunicationManager.Instance.UpdateButton(btn,
                        //    showCumulative ? count : GetTemporaryCount(i),
                        //    showCumulative ? passCount : GetTemporaryPassCount(i));
                    }
                }


            }
            catch (Exception ex)
            {

            }
        }

        #region 临时值
        private int GetTemporaryCount(int channel)
        {
            // 实现从临时存储或PLC读取临时值的逻辑
            return 0;
        }

        private float GetTemporaryRatio(int channel)
        {
            // 实现获取临时比率的逻辑
            return 0f;
        }

        private int GetTemporaryPassCount(int channel)
        {
            // 实现获取临时通过数的逻辑
            return 0;
        }
        #endregion

        private void TestingWorkstationStatistics_Load(object sender, EventArgs e)
        {
        }

        private void TestingWorkstationStatistics_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                StopTimers();
                Hide();
            }
            catch (Exception ex)
            {

            }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            try
            {
                StopTimers();
                Hide();
            }
            catch (Exception ex)
            {
            }
        }
    }
}


