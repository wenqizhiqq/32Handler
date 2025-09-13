using EW.Hanlder.Common.Commons;
using HandlerData.FileOperation;
using HandlerData.UIData;
using HandlerLog;
using HandlerUI.UIOperation;
using System;
using System.Windows.Forms;

namespace HandlerUI.品种设定.Control
{
    public partial class TestArmView : UserControl,NLanguage.ILangChanged
    {

        public TestArmView()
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
            Init();
        }

        private void Init()
        {
            int index = comboBox_ContactType.SelectedIndex;
            comboBox_ContactType.Items.Clear();
            comboBox_ContactType.Items.Add(GetResxString("直接-接触"));
            comboBox_ContactType.Items.Add(GetResxString("落料-接触"));
            comboBox_ContactType.Items.Add(GetResxString("直接-软接触"));
            comboBox_ContactType.Items.Add(GetResxString("落料-软接触"));
            comboBox_ContactType.SelectedIndex = index < 0 ? 0 : index;
        }
        private string GetResxString(string key)
        {
            return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(), "Language.品种设定", GetType().Name, key);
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
                TestArmInfo _TestArmInfo = HandlerInfo.Instance._VarietySettingInfo._ArmInfo;
                UICommon.LoadDataToControls(_TestArmInfo, this);
                comboBox_ContactType.SelectedIndex = (int)_TestArmInfo._ContactMode;
                radioButton_ON.Checked = _TestArmInfo._VacuumMode;
                radioButton_Off.Checked = !_TestArmInfo._VacuumMode;

                textBox3.Text = _TestArmInfo._PosDataA._AbsorptionSite[0].ToString();
                textBox5.Text = _TestArmInfo._PosDataA._AbsorptionSite[1].ToString();
                textBox4.Text = _TestArmInfo._PosDataB._AbsorptionSite[0].ToString();
                textBox6.Text = _TestArmInfo._PosDataB._AbsorptionSite[1].ToString();

                textBox10.Text = _TestArmInfo._PosDataA._DischargePosition[0].ToString();
                textBox8.Text = _TestArmInfo._PosDataA._DischargePosition[1].ToString();
                textBox9.Text = _TestArmInfo._PosDataB._DischargePosition[0].ToString();
                textBox7.Text = _TestArmInfo._PosDataB._DischargePosition[1].ToString();

                textBox12.Text = _TestArmInfo._PosDataA._TestHeight.ToString();
                textBox11.Text = _TestArmInfo._PosDataB._TestHeight.ToString();

                textBox14.Text = _TestArmInfo._PosDataA._BlankingOffset.ToString();
                textBox13.Text = _TestArmInfo._PosDataB._BlankingOffset.ToString();

                textBox18.Text = _TestArmInfo._PosDataA._ContactPosition[0].ToString();
                textBox16.Text = _TestArmInfo._PosDataA._ContactPosition[1].ToString();
                textBox17.Text = _TestArmInfo._PosDataB._ContactPosition[0].ToString();
                textBox15.Text = _TestArmInfo._PosDataB._ContactPosition[1].ToString();

                textBox20.Text = _TestArmInfo._PosDataA._FinalCalibrationValue.ToString();
                textBox19.Text = _TestArmInfo._PosDataB._FinalCalibrationValue.ToString();

                textBox22.Text = _TestArmInfo._CalibrationOffset[0].ToString();
                textBox21.Text = _TestArmInfo._CalibrationOffset[1].ToString();

                switch (_TestArmInfo._TestMode)
                {
                    case TestArmInfo_TestMode.正常工作:
                        radioButton3.Checked = true;
                        break;
                    case TestArmInfo_TestMode.自动校准模式:
                        radioButton4.Checked = true;
                        break;
                    case TestArmInfo_TestMode.实验模式:
                        radioButton5.Checked = true;
                        switch (_TestArmInfo._ExperimentalMode)
                        {
                            case TestArmInfo_实验模式.重复:
                                checkBox3.Checked = true;
                                break;
                            case TestArmInfo_实验模式.不测试:
                                checkBox4.Checked = true;
                                break;
                            case TestArmInfo_实验模式.下压前确定:
                                checkBox5.Checked = true;
                                break;
                        }
                        break;
                }
                textBox31.Text = _TestArmInfo._管退力范围[0].ToString();
                textBox30.Text = _TestArmInfo._管退力范围[1].ToString();
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"模式设定 下 测试臂 界面 初始化参数失败", ex);
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                TestArmInfo testArmInfo = new TestArmInfo();
                UICommon.SaveDataFromControls(testArmInfo, this);
                testArmInfo._VacuumMode = radioButton_ON.Checked ? true : false;
                testArmInfo._PosDataA._AbsorptionSite[0] = Convert.ToDouble(textBox3.Text);
                testArmInfo._PosDataA._AbsorptionSite[1] = Convert.ToDouble(textBox5.Text);
                testArmInfo._PosDataB._AbsorptionSite[0] = Convert.ToDouble(textBox4.Text);
                testArmInfo._PosDataB._AbsorptionSite[1] = Convert.ToDouble(textBox6.Text);

                testArmInfo._PosDataA._DischargePosition[0] = Convert.ToDouble(textBox10.Text);
                testArmInfo._PosDataA._DischargePosition[1] = Convert.ToDouble(textBox8.Text);
                testArmInfo._PosDataB._DischargePosition[0] = Convert.ToDouble(textBox9.Text);
                testArmInfo._PosDataB._DischargePosition[1] = Convert.ToDouble(textBox7.Text);

                testArmInfo._PosDataA._TestHeight = Convert.ToDouble(textBox12.Text);
                testArmInfo._PosDataB._TestHeight = Convert.ToDouble(textBox11.Text);

                testArmInfo._PosDataA._BlankingOffset = Convert.ToDouble(textBox14.Text);
                testArmInfo._PosDataB._BlankingOffset = Convert.ToDouble(textBox13.Text);

                testArmInfo._PosDataA._ContactPosition[0] = Convert.ToDouble(textBox18.Text);
                testArmInfo._PosDataA._ContactPosition[1] = Convert.ToDouble(textBox16.Text);
                testArmInfo._PosDataB._ContactPosition[0] = Convert.ToDouble(textBox17.Text);
                testArmInfo._PosDataB._ContactPosition[1] = Convert.ToDouble(textBox15.Text);

                testArmInfo._PosDataA._FinalCalibrationValue = Convert.ToDouble(textBox20.Text);
                testArmInfo._PosDataB._FinalCalibrationValue = Convert.ToDouble(textBox19.Text);


                testArmInfo._CalibrationOffset[0] = Convert.ToDouble(textBox22.Text);
                testArmInfo._CalibrationOffset[1] = Convert.ToDouble(textBox21.Text);
                if (radioButton3.Checked)
                {
                    testArmInfo._TestMode = TestArmInfo_TestMode.正常工作;
                }
                else if (radioButton4.Checked)
                {
                    testArmInfo._TestMode = TestArmInfo_TestMode.自动校准模式;
                }
                else if (radioButton5.Checked)
                {
                    testArmInfo._TestMode = TestArmInfo_TestMode.实验模式;
                    if (checkBox3.Checked)
                    {
                        testArmInfo._ExperimentalMode = TestArmInfo_实验模式.重复;
                    }
                    else if (checkBox4.Checked)
                    {
                        testArmInfo._ExperimentalMode = TestArmInfo_实验模式.不测试;
                    }
                    else if (checkBox5.Checked)
                    {
                        testArmInfo._ExperimentalMode = TestArmInfo_实验模式.下压前确定;
                    }
                }
                testArmInfo._管退力范围[0] = Convert.ToDouble(textBox31.Text);
                testArmInfo._管退力范围[1] = Convert.ToDouble(textBox30.Text);
                HandlerInfo.Instance._VarietySettingInfo._ArmInfo = testArmInfo;
                HandlerInfo.Instance.SaveVarietySettingInfo();
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"模式设定 下 测试臂 界面 保存参数失败", ex);
            }
        }
    }
}
