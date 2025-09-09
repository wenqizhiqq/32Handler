using EW.Hanlder.Common.Commons;
using HandlerData.FileOperation;
using HandlerData.UIData;
using HandlerLog;
using HandlerUI.UIOperation;
using NVarConfig;
using System;
using System.Windows.Forms;

namespace HandlerUI.品种设定.Control
{
    public partial class TempParamView : UserControl,NLanguage.ILangChanged
    {
        private string[] _TempType = { "高温模式", "低温模式", "常温模式" };
        public TempParamView()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
            Init();
            TextBoxKeyPressHelper.Instance.ProcessControlsRecursive(this);
        }

        private void Init() 
        {
            comboBox1.Items.Clear();
            foreach (var type in _TempType)
            {
                comboBox1.Items.Add(GetResxString(type));
            }
            TempParamInfo tempParamInfo = HandlerInfo.Instance._VarietySettingInfo._TempParamInfo;
            comboBox1.SelectedIndex = (int)tempParamInfo._TempType;
            InitData(tempParamInfo._TempType, tempParamInfo);
        }
        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.品种设定", this);
            LanguageCHanged();
        }
        private string GetResxString(string key)
        {
            return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(), "Language.品种设定", GetType().Name, key);
        }

        private void LanguageCHanged()
        {
            int index = comboBox1.SelectedIndex;
            comboBox1.Items.Clear();
            foreach (var type in _TempType)
            {
                comboBox1.Items.Add(GetResxString(type));
            }
            comboBox1.SelectedIndex = index;
        }

        private void InitData(TempType tempType, TempParamInfo tempParamInfo)
        {
            try
            {
                switch (tempType)
                {
                    case TempType.HighTemp: { UICommon.LoadDataToControls(tempParamInfo._HighTemp, this); } break;
                    case TempType.RoomTemp: { UICommon.LoadDataToControls(tempParamInfo._RoomTemp, this); } break;
                    case TempType.LowTemp: { UICommon.LoadDataToControls(tempParamInfo._LowTemp, this); } break;
                }
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"模式设定 下的 温度 界面的 初始化参数失败", ex);
            }
        }
        /// <summary>
        /// 绑定配方改变
        /// </summary>
        /// <param name="action"></param>
        public void RegisterVarietylChanged(Action<Action> subscribe)
        {
            subscribe(Init);
        }

        private void button_OK_Click(object sender, EventArgs e)
        {
            try
            {
                TempParamInfo tempParamInfo = HandlerInfo.Instance._VarietySettingInfo._TempParamInfo;
                tempParamInfo._TempType = (TempType)comboBox1.SelectedIndex;
                switch (tempParamInfo._TempType)
                {
                    case TempType.HighTemp: { UICommon.SaveDataFromControls(tempParamInfo._HighTemp, this); } break;
                    case TempType.RoomTemp: { UICommon.SaveDataFromControls(tempParamInfo._RoomTemp, this); } break;
                    case TempType.LowTemp: { UICommon.SaveDataFromControls(tempParamInfo._LowTemp, this); } break;
                }
                HandlerInfo.Instance._VarietySettingInfo._TempParamInfo = tempParamInfo;
                HandlerInfo.Instance.SaveVarietySettingInfo();
                HLog.Instance.WriteLogUI($"用户:[{VarInteface.GetInstance().GetCValue("登录用户名称")}] 点击了 模式设定下的温度界面的 应用 按钮");
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"用户:[{VarInteface.GetInstance().GetCValue("登录用户名称")}] 点击了 模式设定下的温度界面的 应用 按钮", ex);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                TempParamInfo tempParamInfo = HandlerInfo.Instance._VarietySettingInfo._TempParamInfo;
                TempType TempType = (TempType)comboBox1.SelectedIndex;
                InitData(TempType, tempParamInfo);
            }
            catch (Exception ex) 
            {
                HLog.Instance.WriteLogUI_Error($"模式设定 下的 温度 界面的 切换温度参数是失败", ex); 
            }
           
        }

       
    }
}
