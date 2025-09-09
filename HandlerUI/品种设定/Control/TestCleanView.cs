using EW.Hanlder.Common.Commons;
using HandlerData.FileOperation;
using HandlerData.UIData;
using HandlerLog;
using HandlerUI.UIOperation;
using HandlerUI.品种设定.UI;
using System;
using System.Windows.Forms;

namespace HandlerUI.品种设定.Control
{
    public partial class TestCleanView : UserControl,NLanguage.ILangChanged
    {
        public string[] _ContactType { get; set; } = { "直接接触", "落料接触" };
        public TestCleanView()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
            Init();
            InitData();
            TextBoxKeyPressHelper.Instance.ProcessControlsRecursive(this);
        }
        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.品种设定", this);

            LanguageCHanged();
        }

        private void LanguageCHanged()
        {
            int index = comboBox1.SelectedIndex;
            comboBox1.Items.Clear();
            for (int i = 0; i < _ContactType.Length; i++)
            {
                comboBox1.Items.Add(GetResxString(_ContactType[i]));
            }
            comboBox1.SelectedIndex = index;
        }

        private string GetResxString(string key)
        {
            return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(), "Language.品种设定", GetType().Name, key);
        }
        private void Init()
        {
            for (int i = 0; i < _ContactType.Length; i++)
            {
                comboBox1.Items.Add(GetResxString(_ContactType[i]));
            }
        }
        /// <summary>
        /// 绑定配方改变
        /// </summary>
        /// <param name="action"></param>
        public void RegisterVarietylChanged(Action<Action> subscribe)
        {
            subscribe(InitData);
        }
        private void InitData()
        {
            try
            {
                TestCleanInfo info = HandlerInfo.Instance._VarietySettingInfo._TestCleanInfo;
                checkBox1.Checked = info._UseTestClean;
                checkBox8.Checked = info._TestVacuum == 0;
                checkBox9.Checked = info._TestVacuum == 1;
                UICommon.LoadDataToControls(info._Conditions, groupBox2);
                UICommon.LoadDataToControls(info._CleanSheep, groupBox3);
                UICommon.LoadDataToControls(info._ContactParameters, groupBox4);
                UICommon.LoadDataToControls(info._Speed, groupBox6);

                textBox10.Text = info._TestHeight._ReleaseHeight[0].ToString();
                textBox11.Text = info._TestHeight._ReleaseHeight[1].ToString();
                textBox13.Text = info._TestHeight._AbsorbHeight[0].ToString();
                textBox12.Text = info._TestHeight._AbsorbHeight[1].ToString();
                textBox15.Text = info._TestHeight._TestContactHeight[0].ToString();
                textBox14.Text = info._TestHeight._TestContactHeight[1].ToString();

                CleanTray.Instance.SetCleanTrayData(info._CleanTrayParam);
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"模式设定 下的 清洁盘 界面的 初始化参数失败", ex);
            }

        }
        /// <summary>
        /// 清洁盘界面
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button3_Click(object sender, EventArgs e)
        {
            CleanTray.Instance.Show();
            HLog.Instance.WriteLogUI($"用户点击了：模式设定  清洁盘  显示清洁信息");
        }
        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                TestCleanInfo info = new TestCleanInfo();
                info._UseTestClean = checkBox1.Checked;
                info._TestVacuum = checkBox8.Checked ? (short)0 : (short)2;
                if (info._TestVacuum == 2)
                    info._TestVacuum = checkBox9.Checked ? (short)1 : (short)2;

                UICommon.SaveDataFromControls(info._Conditions, groupBox2);
                UICommon.SaveDataFromControls(info._CleanSheep, groupBox3);
                UICommon.SaveDataFromControls(info._ContactParameters, groupBox4);
                UICommon.SaveDataFromControls(info._Speed, groupBox6);

                info._TestHeight._ReleaseHeight[0] = Convert.ToDouble(textBox10.Text);
                info._TestHeight._ReleaseHeight[1] = Convert.ToDouble(textBox11.Text);

                info._TestHeight._AbsorbHeight[0] = Convert.ToDouble(textBox13.Text);
                info._TestHeight._AbsorbHeight[1] = Convert.ToDouble(textBox12.Text);

                info._TestHeight._TestContactHeight[0] = Convert.ToDouble(textBox15.Text);
                info._TestHeight._TestContactHeight[1] = Convert.ToDouble(textBox14.Text);

                info._CleanTrayParam = CleanTray.Instance.GetCleanTrayData();

                HandlerInfo.Instance._VarietySettingInfo._TestCleanInfo = info;
                HandlerInfo.Instance.SaveVarietySettingInfo();
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"模式设定 下的 清洁盘 界面的 保存参数失败", ex);
            }
           
        }
    }
}
