using HandlerData.FileOperation;
using HandlerData.TrayNozzleManager;
using HandlerData.UIData;
using HandlerLog;
using HandlerUI.品种设定.UI;
using Newtonsoft.Json; // 需要添加Newtonsoft.Json NuGet包
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI.品种设定.Control
{
    public partial class BinSettingView : UserControl
    {
        public BinSettingView()
        {
            InitializeComponent();
            Init();
        }
        /// <summary>
        /// 绑定配方改变
        /// </summary>
        /// <param name="action"></param>
        public void RegisterVarietylChanged(Action<Action> subscribe)
        {
            subscribe(Init);
        }

        private void Init()
        {
            for (int i = 0; i < 17; i++)
            {
                comboBox_PassBin.Items.Add(i.ToString());
                comboBox_OpenBin.Items.Add(i.ToString());
            }
            InitData();
        }
        
        /// <summary>
        /// 从文件加载数据并按行显示
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>是否加载成功</returns>
        private void InitData()
        {
            try
            {
                comboBox_OpenBin.SelectedIndex = HandlerInfo.Instance._VarietySettingInfo._BinSettingInfo._OpenBinNo;
                comboBox_PassBin.SelectedIndex = HandlerInfo.Instance._VarietySettingInfo._BinSettingInfo._PassBinNo;
                checkBox_Retest.Checked = HandlerInfo.Instance._VarietySettingInfo._BinSettingInfo._Retest;

                binSetingGrid_OnLine.SetData(HandlerInfo.Instance._VarietySettingInfo._BinSettingInfo._OnLineInfo);
                binSetingGrid_OnLineReTest.SetData(HandlerInfo.Instance._VarietySettingInfo._BinSettingInfo._OnLineReTestInfo);
                binSetingGrid_OffLine.SetData(HandlerInfo.Instance._VarietySettingInfo._BinSettingInfo._OffLineInfo);

            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error("初始化Bin设定界面数据失败", ex);
            }
        }

        private void button_OK_Click(object sender, EventArgs e)
        {
            HandlerInfo.Instance._VarietySettingInfo._BinSettingInfo._OpenBinNo = (short)comboBox_OpenBin.SelectedIndex;
            HandlerInfo.Instance._VarietySettingInfo._BinSettingInfo._PassBinNo = (short)comboBox_PassBin.SelectedIndex;
            HandlerInfo.Instance._VarietySettingInfo._BinSettingInfo._Retest = checkBox_Retest.Checked;
            var online = binSetingGrid_OnLine.GetData();
            var onlineRetest = binSetingGrid_OnLineReTest.GetData();
            var offline = binSetingGrid_OffLine.GetData();
            if (online != null && onlineRetest != null && offline != null)
            {
                HandlerInfo.Instance._VarietySettingInfo._BinSettingInfo._OnLineInfo = online;
                HandlerInfo.Instance._VarietySettingInfo._BinSettingInfo._OnLineReTestInfo = onlineRetest;
                HandlerInfo.Instance._VarietySettingInfo._BinSettingInfo._OffLineInfo = offline;
                HandlerInfo.Instance.SaveVarietySettingInfo();
                TrayManager.GetInstance().InitSortBinData();
            }
            else
            {
                //回滚
                Init();
            }
        }

        private void btn_binYield_Ctrl_Click(object sender, EventArgs e)
        {
            BinYieldCardControl.Instance.Show();
        }
    }
}
