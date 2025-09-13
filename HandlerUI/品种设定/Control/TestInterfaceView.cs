using Ew.Data.Models.GPIBs;
using EW.Hanlder.Common.Commons;
using EW.Hanlder.Common.Configs;
using HandlerLog;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI.品种设定.Control
{
    public partial class TestInterfaceView : UserControl,NLanguage.ILangChanged
    {
        public TestInterfaceView()
        {
            InitializeComponent();
            btn_apply.Click += Btn_apply_Click;
            NLanguage.LanguageHelper.Instance.AddControl(this);
            TextBoxKeyPressHelper.Instance.ProcessControlsRecursive(groupBox2);
        }

        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.品种设定", this);
           
        }
        private string GetResxString(string key)
        {
            return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(), "Language.品种设定", GetType().Name, key);
        }

        private void Btn_apply_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_alarm_times.Text.Trim()))
            {
                txt_alarm_times.Focus();
                MessageBox.Show("超时报警时间不能为空！");
                return;
            }
            if (string.IsNullOrWhiteSpace(txt_connect.Text.Trim()))
            {
                txt_connect.Focus();
                MessageBox.Show("最大重连次数不能为空！");
                return;
            }
            if (string.IsNullOrWhiteSpace(txt_H_开测延时.Text.Trim()))
            {
                txt_H_开测延时.Focus();
                MessageBox.Show("开测时间不能为空！");
                return;
            }

            string times = txt_tester_times.Text.Trim();

            if (string.IsNullOrWhiteSpace(times))
            {
                MessageBox.Show("超时时间不能为空！");
                txt_tester_times.Focus();
                return;
            }

            try
            {
                GPIB_ConfigsInfo modbus = new GPIB_ConfigsInfo()
                {
                    CheckType = chck_type.Checked,
                    Check_RS232 = rdo_rs232.Checked,
                    Check_GPIB = rdo_gpib.Checked,
                    Check_TTL = rdo_ttl.Checked,
                    Check_TCP = rdo_tcp.Checked,
                    AwaitTime = Convert.ToUInt16(txt_H_开测延时.Text.Trim()), 
                    GPIB_Address = cmb_address.SelectedIndex.ToString(),
                    MaxRetries = Convert.ToInt32(txt_connect.Text.Trim()), 
                    TimeoutMilliseconds = Convert.ToInt32(txt_tester_times.Text.Trim()),
                    StateTimeout = Convert.ToInt32(txt_alarm_times.Text.Trim())
                };
                IniConfigHelper.Instance.WriteValue(ConfigsManager._GPIB_FilePath, ConfigsManager._ConfigGPIB_Section, ConfigsManager._GPIB_Resource_Key, JsonConvert.SerializeObject(modbus));

                //事件通知gpib数据已被修改
                //EventHandHelper.Instance.SetTestGPIBInterfaceInfo(modbus);
                 
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"GPIB测试接口异常", ex);
            }
        }

        private void Initialize()
        {

            try
            {
                 
                var gpib_Configs = IniConfigHelper.Instance.ReadValue(ConfigsManager._GPIB_FilePath, ConfigsManager._ConfigGPIB_Section, ConfigsManager._GPIB_Resource_Key);
                var entitys = JsonConvert.DeserializeObject<GPIB_ConfigsInfo>(gpib_Configs);
                if (entitys != null)
                { 
                    rdo_gpib.Checked = Convert.ToBoolean(entitys.Check_GPIB);
                    rdo_rs232.Checked = Convert.ToBoolean(entitys.Check_RS232);
                    rdo_tcp.Checked = Convert.ToBoolean(entitys.Check_TCP);
                    rdo_ttl.Checked = Convert.ToBoolean(entitys.Check_TTL);
                    chck_type.Checked = Convert.ToBoolean(entitys.CheckType);
                    txt_H_开测延时.Text = entitys.AwaitTime.ToString(); 
                    cmb_address.SelectedIndex = Convert.ToInt32(entitys.GPIB_Address);
                    txt_alarm_times.Text = entitys.StateTimeout.ToString(); 
                    txt_connect.Text = entitys.MaxRetries.ToString();
                    //事件通知gpib数据已被修改
                    //EventHandHelper.Instance.SetTestGPIBInterfaceInfo(entitys);
                }  
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"InitializeInfo读取延迟时间异常", ex);
            }
        }

        private void TestInterfaceView_Load(object sender, EventArgs e)
        {
            Initialize();
        }

        private void txt_connect_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBoxKeyPressHelper.Instance.TextBox_Decimal_KeyPress(sender, e);
        }
    }
}
