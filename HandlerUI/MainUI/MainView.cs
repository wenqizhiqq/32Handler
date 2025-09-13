using HandlerUI.品种设定.UI;
using NVarConfig;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using HandlerLog;
using HandlerData.FileOperation;
using HandlerData.UIData;
using HandlerData.TrayNozzleManager;
using HandlerData.UPHData;
using HandlerUI.UIOperation;

namespace HandlerUI
{
    public partial class MainView : UserControl,NLanguage.ILangChanged
    {
        private event Action _VarietyChanged;
        /// <summary>
        /// 更新状态定时器
        /// </summary>
        private Timer _UpdateStatusTimer = new Timer();
        /// <summary>
        /// 检测模组行数
        /// </summary>
        public int _CheckRow { get;private set; }
        /// <summary>
        /// 检测模组列数
        /// </summary>
        public int _CheckCol { get;private set; }
        /// <summary>
        /// 变量
        /// </summary>
        private VarInteface m_reg = VarInteface.GetInstance();
        /// <summary>
        /// 系统状态
        /// </summary>
        NProcUnit.SystemStatus m_PreSystemStatus = NProcUnit.SystemStatus.未初始化;

        private string[] _TestSiteData;//后续替换为变量
       
        public MainView()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
        }
        private void MainView_Load(object sender, EventArgs e)
        {
            Init();
        }
        /// <summary>
        /// 初始化
        /// </summary>
        private void Init()
        {
            _UpdateStatusTimer.Interval = 500;
            _UpdateStatusTimer.Tick += new EventHandler(UpdateStatus_Tick);
            _UpdateStatusTimer.Start();
            InitEvent();
            InitVariety();
        }
        private void InitVariety()
        {
            VarietyMaintenance.Instance.SetVarietyChangeCallBack(OnVarietyNameChanged);
            VarietyMaintenance.Instance.UpdateAllVarietyName();
            OnTestChannelChanged();
        }
        private void InitEvent()
        {
            TestMode.Instance.RegisterTestChannelChanged(OnTestChannelChanged);
            ///绑定配方改变事件
            BinSetting.Instance.RegisterVarietylChanged(AddVarietyChangedHandler);
            TempParam.Instance.RegisterVarietylChanged(AddVarietyChangedHandler);
            TestArm.Instance.RegisterVarietylChanged(AddVarietyChangedHandler);
            TestClean.Instance.RegisterVarietylChanged(AddVarietyChangedHandler);
            TestMode.Instance.RegisterVarietylChanged(AddVarietyChangedHandler);
            TrayDefinition.Instance.RegisterVarietylChanged(AddVarietyChangedHandler);

            trayStatus_Load.SetMaterialsSource(TrayManager.GetInstance().m_LoadTray, trayStatus_Load.Tag.ToString());
            trayStatus_Temp1.SetMaterialsSource(TrayManager.GetInstance().m_TempTray1, trayStatus_Temp1.Tag.ToString());
            trayStatus_Temp2.SetMaterialsSource(TrayManager.GetInstance().m_TempTray2, trayStatus_Temp2.Tag.ToString());
            trayStatus_Fix1.SetMaterialsSource(TrayManager.GetInstance().m_Fix1ULoadTray, trayStatus_Fix1.Tag.ToString());
            trayStatus_Fix2.SetMaterialsSource(TrayManager.GetInstance().m_Fix2ULoadTray, trayStatus_Fix2.Tag.ToString());
            trayStatus_Fix3.SetMaterialsSource(TrayManager.GetInstance().m_Fix3ULoadTray, trayStatus_Fix3.Tag.ToString());
            trayStatus_Auto1.SetMaterialsSource(TrayManager.GetInstance().m_Auto1ULoadTray, trayStatus_Auto1.Tag.ToString());
            trayStatus_Auto2.SetMaterialsSource(TrayManager.GetInstance().m_Auto2ULoadTray, trayStatus_Auto2.Tag.ToString());
            trayStatus_Auto3.SetMaterialsSource(TrayManager.GetInstance().m_Auto3ULoadTray, trayStatus_Auto3.Tag.ToString());

            YieldData.Instance.RegisterDataChangedEvent(OnYieldDataChanged);
            YieldData.Instance.InitData();
        }
        public void OnTestChannelChanged()
        {
            _TestSiteData = HandlerInfo.Instance._VarietySettingInfo._TestMode._SiteData;
            _CheckRow = HandlerInfo.Instance._VarietySettingInfo._TestMode._TestRow;
            _CheckCol = HandlerInfo.Instance._VarietySettingInfo._TestMode._TestCol;
            InitTestChannel();
        }
        public void AddVarietyChangedHandler(Action handler)
        {
            _VarietyChanged += handler; 
        }
        /// <summary>
        /// 定时器
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UpdateStatus_Tick(object sender, EventArgs e)
        {
            try
            {
                {   //更新系统状态
                    NProcUnit.SystemStatus curStatus = NProcUnit.Unit.GetInstance().SystemStatus;
                    if (m_PreSystemStatus != curStatus)
                    {
                        SetSystemStatus(NProcUnit.Unit.GetInstance().SystemStatus);
                        m_PreSystemStatus = curStatus;
                    }
                }
            }
            catch (System.Exception ex )
            {
                HLog.Instance.WriteLogUI_Error("主界面 MainView 定时器刷新异常", ex);
            }
        }

        private void OnYieldDataChanged()
        {
            UICommon.LoadDataToControls(YieldData.Instance, groupBox2);
        }
        
        /// <summary>
        /// 设置工作状态
        /// </summary>
        /// <param name="sts"></param>
        private void SetSystemStatus(NProcUnit.SystemStatus sts)
        {
            string text = "", textname = "";
            Color txtColor = Color.Red;
            textname = sts.ToString() + ".Text";
            var str = GetResxString(textname);
            text += str;

            //string[] statusArr = { "未初始化", "流程报警", "未复位", "复位中", "就绪", "工作中", "暂停工作" };
            if (!string.IsNullOrEmpty(str) && !str.Equals(StatusText.Text))
            {//状态改变就更新
                switch (sts)
                {
                    case NProcUnit.SystemStatus.复位中:
                    case NProcUnit.SystemStatus.就绪:
                    case NProcUnit.SystemStatus.工作中:
                        txtColor = Color.Green;
                        break;
                    case NProcUnit.SystemStatus.暂停工作:
                        txtColor = Color.OrangeRed;
                        break;
                    default:
                        break;
                }
                StatusText.Text = GetResxString(textname);
                StatusText.ForeColor = txtColor;
            }
        }
        /// <summary>
        /// 初始化检测通道
        /// </summary>
        private void InitTestChannel()
        {
            try
            {
                dataGridView_TestSite.Rows.Clear();
                dataGridView_TestSite.Columns.Clear();
                char rowHead = 'a';
                dataGridView_TestSite.AllowUserToAddRows = false;//不可自动添加行
                dataGridView_TestSite.ColumnCount = _CheckCol;
                for (ushort i = 0; i < _CheckCol && rowHead <= 'z'; rowHead++, i++)
                {
                    dataGridView_TestSite.Columns[i].Name = rowHead.ToString();//初始化列头内容
                }
                dataGridView_TestSite.RowHeadersVisible = true; //隐藏航头
                dataGridView_TestSite.RowCount = _CheckRow * 2; //两个检测模组 
                rowHead = 'A';
                for (ushort i = 0; i < dataGridView_TestSite.RowCount && rowHead < 'Z'; rowHead++, i++)
                {
                    dataGridView_TestSite.Rows[i].HeaderCell.Value = rowHead.ToString(); //初始化航头
                }
                ushort num = 0;
                for (ushort rowIndex = 0; rowIndex < dataGridView_TestSite.RowCount; rowIndex++)
                {
                    if (dataGridView_TestSite.Rows[rowIndex].IsNewRow)
                        continue;
                    for (ushort colIndex = 0; colIndex < dataGridView_TestSite.ColumnCount; colIndex++)
                    {
                        string cellValue = "---";
                        if (num < _TestSiteData?.Length)
                        {
                            // 生成带Site前缀的值（如"Site1"）
                            cellValue = _TestSiteData[num] != "---" ? $"Site{_TestSiteData[num]}" : "---";
                        }
                        dataGridView_TestSite.Rows[rowIndex].Cells[colIndex].Value = cellValue;
                        dataGridView_TestSite.Rows[rowIndex].Cells[colIndex].Style.BackColor = Color.Green;
                        num++;
                    }
                }
                foreach (DataGridViewRow row in dataGridView_TestSite.Rows)
                {
                    row.Height = ((dataGridView_TestSite.Height - dataGridView_TestSite.ColumnHeadersHeight) / dataGridView_TestSite.RowCount);
                }
                dataGridView_TestSite.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView_TestSite.ReadOnly = true; // 设为只读
                dataGridView_TestSite.BorderStyle = BorderStyle.Fixed3D;
                dataGridView_TestSite.CellBorderStyle = DataGridViewCellBorderStyle.Single;
                dataGridView_TestSite.AllowUserToResizeColumns = false; //禁止列拖动
                dataGridView_TestSite.AllowUserToResizeRows = false;//禁止航拖动
                                                                    //设置居中
                dataGridView_TestSite.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView_TestSite.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error("初始化主界面通道数据失败", ex);
            }
          
        }

        /// <summary>
        /// 获取翻译
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private string GetResxString(string key)
        {
            return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(),
                "Language.MainUI", GetType().Name, key);
        }
        /// <summary>
        /// 实现多语言接口
        /// </summary>
        /// <param name="lang"></param>
        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.MainUI", this);
        }

        private void button1_Click(object sender, EventArgs e)
        {


            //string ok = GetResxString("确定");
            //NMessageBox.NMessageBox.Show(GetResxString("button1_Click_Msg.Text") + 0, " ",
            //    MessageBoxButtons.OK, MessageBoxIcon.Asterisk, "", ok, ok);//设置语言错误: "

            //UserManager.GetInstance().Login("1", "1");
            //string ret;
            //var s = NLanguage.LanguageHelper.Instance.GetCurrentLanguage();
            //if (s == "zh-CN")
            //{
            //    ret = NLanguage.LanguageHelper.Instance.SetLanguage("en-US");
            //}
            //else
            //{
            //    ret = NLanguage.LanguageHelper.Instance.SetLanguage("zh-CN");
            //}
            //if (!string.IsNullOrWhiteSpace(ret))
            //{
            //    NMessageBox.NMessageBox.Show(GetResxString("button1_Click_Msg.Text") + ret, " ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, "", GetResxString("msg_btn_ok.Text"));//设置语言错误: "
            //}

            //for (short i = 0; i < 10; i++)
            //{
            //    TrayManager.GetInstance().m_OKULoadTray.setTrayMaterialStatus(i, i, true);
            //}
            //TrayManager.GetInstance().m_OKULoadTray.setTrayMaterialStatus(0, 1, true);
        }

        public void OnVarietyNameChanged(List<string> nameList)
        {
            comboBox_VarietyName.SelectedIndexChanged -= comboBox_VarietyName_SelectedIndexChanged;
            if (nameList != null)
            {
                comboBox_VarietyName.Items.Clear();
                foreach (string name in nameList) { comboBox_VarietyName.Items.Add(name); }
            }
            comboBox_VarietyName.Text = m_reg.GetCValue("当前配方");
            comboBox_VarietyName.SelectedIndexChanged += comboBox_VarietyName_SelectedIndexChanged;
        }

        private void comboBox_VarietyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //NProcUnit.SystemStatus curStatus = NProcUnit.Unit.GetInstance().SystemStatus;
                //if (curStatus != NProcUnit.SystemStatus.就绪)
                //{
                //    MessageBox.Show("请在 [就绪] 状态下 切换配方");
                //    return;
                //}
                comboBox_VarietyName.SelectedIndexChanged -= comboBox_VarietyName_SelectedIndexChanged;
                DialogResult dialogResult = MessageBox.Show($"是否要切换为配方[{comboBox_VarietyName.Text}]", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    HLog.Instance.WriteLogUI($"  切换了配方切换前:[{m_reg.GetCValue("当前配方")}] 切换后:[{comboBox_VarietyName.Text}]");
                    m_reg.SetCValue("当前配方", comboBox_VarietyName.Text);
                    VarietySettingInfo._CurVarietySettingInfoName = m_reg.GetCValue("当前配方");
                    HandlerInfo.Instance.LoadVarietySettingInfo();
                    OnVarietyChanged();
                }
                else
                {
                    comboBox_VarietyName.Text = m_reg.GetCValue("当前配方");
                }
                comboBox_VarietyName.SelectedIndexChanged += comboBox_VarietyName_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"  切换了配方失败 ：切换前:[{m_reg.GetCValue("当前配方")}] 切换后:[{comboBox_VarietyName.Text}]", ex);
            }
          
        }
        private void OnVarietyChanged()
        {
            _VarietyChanged?.Invoke();
        }
        /// <summary>
        /// 开批
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click(object sender, EventArgs e)
        {
            UICommon.SaveDataFromControls(YieldData.Instance, groupBox2);
            HLog.Instance.WriteLogUI($"  点击了开批");

        }
        /// <summary>
        /// 结批
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button3_Click(object sender, EventArgs e)
        {
            HLog.Instance.WriteLogUI($"  点击了结批");
        }
        /// <summary>
        /// 清零
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button4_Click(object sender, EventArgs e)
        {
            YieldData.Instance.ResetAllData();
            HLog.Instance.WriteLogUI($"  点击了清零");
        }

        private void 检测取料_Click(object sender, EventArgs e)
        {
            NProcUnit.Unit.GetInstance().PRun(1, 1);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            //TrayManager.GetInstance().m_FrontCarryULoadTray.InitPointParam();
            //TrayManager.GetInstance().m_LoadNozzle.ResetAllNozzleMaterial();
        }
    }
}
