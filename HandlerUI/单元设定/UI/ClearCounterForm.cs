
using Ew.Data.Models.GPIBs;
using EW.Hanlder.Common.Configs;
using HandlerLog;
using HandlerUI.品种设定.UI;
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
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI.单元设定.UI
{
    public partial class ClearCounterForm : Form
    {

        public static ClearCounterForm Instance { get { return _instance; } }
        private static readonly ClearCounterForm _instance = new ClearCounterForm();


        public ClearCounterForm()
        {
            InitializeComponent();
            btn_exceue.Click += Btn_exceue_Click;
            btn_exit.Click += Btn_exit_Click;
        }

        private void Btn_exit_Click(object sender, EventArgs e)
        {
            Hide();
        }

        private void Btn_exceue_Click(object sender, EventArgs e)
        {
            try
            {
                CleaerCounter cleaerCounter = new CleaerCounter()
                {
                    H_报警计数 = check_报警计数.Checked,
                    H_测试统计 = check_报警计数.Checked,
                    H_上料计数 = check_上料计数.Checked,
                    H_接触次数 = check_接触次数.Checked,
                    H_下料计数 = check_下料计数.Checked,
                    H_时间数据 = check_时间数据.Checked,
                };
                var json = JsonConvert.SerializeObject(cleaerCounter);
                IniConfigHelper.Instance.WriteValue(ConfigsManager.clearCounterFilePath, ConfigsManager._ConfigSection, ConfigsManager._ConfigSection, json);

            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"计数器清零异常", ex);
            }
        }

        private void ClearCounterForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Hide();
            e.Cancel = true;
        }

        private void Initialize()
        {

            try
            {
                var json = IniConfigHelper.Instance.ReadValue(ConfigsManager.clearCounterFilePath, ConfigsManager._ConfigSection, ConfigsManager._ConfigSection);
                var entitys = JsonConvert.DeserializeObject<CleaerCounter>(json);
                if (entitys != null)
                {
                    check_报警计数.Checked = entitys.H_报警计数;
                    check_报警计数.Checked = entitys.H_报警计数;
                    check_上料计数.Checked = entitys.H_上料计数;
                    check_接触次数.Checked = entitys.H_接触次数;
                    check_下料计数.Checked = entitys.H_下料计数;
                    check_时间数据.Checked = entitys.H_时间数据;
                }
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"Initialize异常", ex);
            }
        }

        private void ClearCounterForm_Load(object sender, EventArgs e)
        {
            Initialize();
        }
    }
}
