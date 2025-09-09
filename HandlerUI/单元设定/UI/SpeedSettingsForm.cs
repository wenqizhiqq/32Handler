
using EW.Hanlder.Common.Configs;
using HandlerUI.状态显示.UI;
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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI.单元设定.UI
{
    public partial class SpeedSettingsForm : Form
    {
        private static readonly Lazy<SpeedSettingsForm> _instance = new Lazy<SpeedSettingsForm>(() => new SpeedSettingsForm());
        public static SpeedSettingsForm Instance => _instance.Value;

        Dictionary<string, int> keyTrackBarValuePairs = new Dictionary<string, int>();
        private ToolTip trackBarToolTip = new ToolTip();
        private bool _isLoading = false;
        public SpeedSettingsForm()
        {
            InitializeComponent();

            InitializeAllTrackBars();
            _isLoading = true;
        }

        private void InitializeAllTrackBars()
        {
            //所有轴
            SetupTrackBar(uiTrackBar_axios, lb_H_自动运行速率);
            SetupTrackBar(uiTrackBar_speed, lb_speed);
            //上料臂
            SetupTrackBar(uiTrackBar_Index_arm1_speed, lb_H_左上料速度比例);
            SetupTrackBar(uiTrackBar_Index_arm1_speed1, lb_index_speed);
            SetupTrackBar(uiTrackBar_Index_arm1_z_speed, lb_index_z_arm1);
            SetupTrackBar(uiTrackBar_Index_arm1_z_speed1, lb_index_z_speed);
            //下料臂
            SetupTrackBar(uiTrackBar_Index_arm2_speed, lb_speed1);
            SetupTrackBar(uiTrackBar_Index_arm2_speed1, lb_speed2);
            SetupTrackBar(uiTrackBar_Index_arm2_z_speed, lb_z_speed1);
            SetupTrackBar(uiTrackBar_Index_arm2_z_speed1, lb_z_speed2);

            //运料小车
            SetupTrackBar(uiTrackBar_shttule1, lb_shuttle1);
            SetupTrackBar(uiTrackBar_shttule2, lb_shuttle2);
            //空盘传送臂
            SetupTrackBar(uiTrackBar_trayempty1, lb_trayempty1);
            SetupTrackBar(uiTrackBar_trayempty2, lb_trayempty2);
            //测试臂
            SetupTrackBar(uiTrackBar_testarm1, lb_test1);
            SetupTrackBar(uiTrackBar_testarm2, lb_test2);

            SetupTrackBar(uiTrackBar_H_料仓Z速度比例, lb_H_料仓Z速度比例);
            SetupTrackBar(uiTrackBar_H_料仓Z加减速比例, lb_H_料仓Z加减速比例);
            btnapplay.Click += Btnapplay_Click;
        }

        private void Btnapplay_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. 检查数据有效性
                if (keyTrackBarValuePairs == null || keyTrackBarValuePairs.Count == 0)
                {
                    return;
                }

                // 2. 保存配置到INI文件
                SaveSpeedConfigToIni();

                // 3. 写入配置
                WriteSpeedSettingsToPLC();
                 
            }
            catch (Exception ex)
            {
            

                // 显示错误提示给用户
                MessageBox.Show("速度设置应用失败，请查看日志获取详细信息", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 保存速度配置到INI文件
        /// </summary>
        private void SaveSpeedConfigToIni()
        {
            
            IniConfigHelper.Instance.WriteValue(ConfigsManager.speedFilePath, ConfigsManager._ConfigSection, ConfigsManager.speedKey, JsonConvert.SerializeObject(keyTrackBarValuePairs));
      
        }

        /// <summary>
        /// 将速度设置写入PLC寄存器
        /// </summary>
        private void WriteSpeedSettingsToPLC()
        {
            try
            {
               
            }
            catch (Exception ex)
            {
                
            }

            ////keyTrackBarValuePairs.Clear();
        }

        private void SetupTrackBar(UITrackBar uITrackBar, UILabel uILabel, int uITrackBarVal = 30)
        {

            try
            {

                // 初始化显示
                UpdatePercentageDisplay(uITrackBar, uILabel);
             
                // 绑定事件 
                uITrackBar.ValueChanged += (sender, e) =>
                {
                    uiTrackBar3_ValueChanged(sender, e, uITrackBar, uILabel);
                };
                uITrackBar.MouseMove += (sender, e) =>
                {
                    uiTrackBar_axios_MouseMove(sender, e, uITrackBar);
                };
            }
            catch (Exception ex)
            {
                 
            }
        }

        /// <summary>
        /// 根据当前TrackBar值的变化更新相关联的TrackBar和Label控件
        /// </summary>
        /// <param name="changedTrackBar">值发生变化的TrackBar控件</param>
        private void UpdateRelatedTrackBars(UITrackBar changedTrackBar)
        {
            try
            {
                // 根据不同的TrackBar确定要更新的控件标签条件
                string tagFilter = changedTrackBar.Name.Equals("uiTrackBar_speed")
                    ? "加减速比例"
                    : "速度比例|H_自动运行速率";

                // 获取符合条件的所有TrackBar控件
                var relatedTrackBars = uiPanel1.Controls
                    .OfType<Sunny.UI.UITrackBar>()
                    .Where(tb => tb.Tag != null && Regex.IsMatch(tb.Tag.ToString(), tagFilter))
                    .ToList();

                // 获取符合条件的所有Label控件
                var relatedLabels = uiPanel1.Controls
                    .OfType<Sunny.UI.UILabel>()
                    .Where(lb => lb.Tag != null && Regex.IsMatch(lb.Tag.ToString(), tagFilter))
                    .ToList();

                // 检查控件数量是否匹配
                if (relatedTrackBars.Count != relatedLabels.Count)
                { 
                    return;
                }

                // 更新所有关联控件的显示
                for (int i = 0; i < relatedTrackBars.Count; i++)
                {
                    UpdatePercentageDisplay(relatedTrackBars[i], relatedLabels[i], changedTrackBar.Value);
                }
            }
            catch (Exception ex)
            { 
            }
        } 

        private void uiTrackBar3_ValueChanged(object sender, System.EventArgs e, UITrackBar uITrackBar, UILabel uILabel)
        {
            if (_isLoading)
            {
                return;
            }
            if (uITrackBar.Tag == null)
            {
                return;
            }
            string trackBarTagVal = Convert.ToString(uITrackBar.Tag);
            int value = uITrackBar.Value;
            if (value > 0)
            {
                keyTrackBarValuePairs[trackBarTagVal] = value;
            }

            if (uITrackBar.Name.Equals("uiTrackBar_axios") || uITrackBar.Name.Equals("uiTrackBar_speed"))
            {
                UpdateRelatedTrackBars(uITrackBar);
            }
            else
            {
                UpdatePercentageDisplay(uITrackBar, uILabel);
            }
        }


        private void uiTrackBar_axios_MouseMove(object sender, MouseEventArgs e, UITrackBar uITrackBar)
        {
            // 显示鼠标位置的提示
            if (e.Button == MouseButtons.None)
            {
                float pos = (float)e.X / uITrackBar.Width;
                int value = (int)(pos * (uITrackBar.Maximum - uITrackBar.Minimum)) + uITrackBar.Minimum;
                value = Math.Max(uITrackBar.Minimum, Math.Min(uITrackBar.Maximum, value));
                trackBarToolTip.SetToolTip(uITrackBar, $"{value}%");
            }
        }

        private void UpdatePercentageDisplay(UITrackBar uITrackBar, UILabel uILabel, int allValue = 0)
        {
            try
            {
                int value = allValue == 0 ? uITrackBar.Value : allValue;
                // 配置TrackBar属性
                uITrackBar.Minimum = 0;
                uITrackBar.Maximum = 100;
                uITrackBar.Value = value;

                // 自定义样式  
                uITrackBar.BackColor = Color.LightGray;

                if (uILabel != null)
                {
                    // 更新显示控件
                    uILabel.Text = $"{value}%";

                    // 根据值改变颜色 
                    if (value < 30)
                    {
                        uILabel.ForeColor = Color.Red;
                    }
                    else if (value < 70)
                    {
                        uILabel.ForeColor = Color.Orange;
                    }
                    else
                    {
                        uILabel.ForeColor = Color.Green;
                    }
                }



                // 调用速度调整方法
                //  AdjustProcessingSpeed(value);
            }
            catch (Exception ex)
            { 
            }
        }

        private void AdjustProcessingSpeed(int percentage)
        {
            //   计算处理间隔
            double speedFactor = percentage / 100.0;
            int processingInterval = (int)(1000 / speedFactor); // 毫秒

            Console.WriteLine($"当前速度比率: {percentage}%, 处理间隔: {processingInterval}ms");

        }

         
        /// <summary>
        /// 从配置文件中加载轨道条(TrackBar)的设置值并更新UI显示
        /// </summary>
        public void LoadTrackBarSettings()
        {
            _isLoading = true;
            try
            {
                // 从配置文件读取JSON格式的速度设置
                var json = IniConfigHelper.Instance.ReadValue(ConfigsManager.speedFilePath, ConfigsManager._ConfigSection, ConfigsManager.speedKey);

                if (string.IsNullOrEmpty(json))
                {
                    return; // 无配置数据时直接返回
                }

                // 反序列化JSON为字典<string, int>
                var loadedSettings = JsonConvert.DeserializeObject<Dictionary<string, int>>(json);
                if (loadedSettings == null || loadedSettings.Count == 0)
                {
                    return; // 反序列化失败或空字典时返回
                }
                keyTrackBarValuePairs = loadedSettings;
              
                // 获取UI面板中所有带Tag的TrackBar和Label控件
                //string tagFilter = changedTrackBar.Name.Equals("uiTrackBar_speed")
                //    ? "加减速比例"
                //    : "速度比例|H_自动运行速率";
                var trackBars = uiPanel1.Controls
                    .OfType<Sunny.UI.UITrackBar>()
                      .OrderBy(x => x.TabIndex)
                    .Where(tb => tb.Tag != null)
                    .Select((tb, index) => new { trackBar = tb, Index = index })

                    .ToList();


                var labels = uiPanel1.Controls
                    .OfType<Sunny.UI.UILabel>()
                        .OrderBy(x => x.TabIndex)
                    .Where(lb => lb.Tag != null)
                    .ToList();

                // 确保TrackBar和Label数量匹配
                if (trackBars.Count != labels.Count)
                { 
                    return;
                }

                // 更新每个TrackBar的值和对应的Label显示
                //  for (int i = 0; i < trackBars.Count; i++)
                foreach (var item in trackBars)
                {

                    string tag = item.trackBar.Tag.ToString();
                    
                    var tempData = loadedSettings.Where(x => x.Key.Equals(tag));
                    if (tempData == null)
                    {
                        continue;
                    }
                    //  var temp = tempData.FirstOrDefault();
                    if (loadedSettings.TryGetValue(tag, out int savedValue))
                    {
                        UpdatePercentageDisplay(item.trackBar, labels[item.Index], savedValue);
                    }
                }
                _isLoading = false;
            }
            catch (Exception ex)
            { 
            }
        }

        private void SpeedSettingsForm_Load(object sender, EventArgs e)
        {
            LoadTrackBarSettings();

            //_isLoading = false;
        }

        private void SpeedSettingsForm_FormClosing(object sender, FormClosingEventArgs e)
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

    public class SpeedInfo
    {
        public string SpeedName { get; set; }
        public int Values { get; set; }
    }
}
