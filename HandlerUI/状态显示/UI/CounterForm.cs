 
using Sunny.UI;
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
using EW.Hanlder.Common.Commons;
using Ew.Data.Models;

namespace HandlerUI.状态显示.UI
{
    public partial class CounterForm : Form
    {
        private static readonly Lazy<CounterForm> _instance = new Lazy<CounterForm>(() => new CounterForm());
        public static CounterForm Instance => _instance.Value;

        public CounterForm()
        {
            InitializeComponent();
           
        }

        public void LoadInfo() { }

        private void Instance_StatisticsDataChanged(int obj)
        {
            try
            {
                lb_load_in.InvokeIfRequired(() => lb_load_in.Text = obj.ToString());
            }
            catch (Exception ex)
            { 
            }
        }

        private void Instance_CounterChanged(CounterInfo obj)
        {
            try
            {
                //H_OK料盘当前数量    	MW12092
                //H_NG1料盘当前数量   	MW12093
                //H_NG2料盘当前数量   	MW12094
                //H_缓存1料盘当前数量 	MW12095
                //H_缓存2料盘当前数量 	MW12096
                //H_缓存3料盘当前数量 	MW12097

                lb_auto1.InvokeIfRequired(() => lb_auto1.Text = obj.TrayOk.ToString());
                lb_auto1_rate.InvokeIfRequired(() => lb_auto1_rate.Text = obj.TrayOkRate.ToString());

                lb_auto2.InvokeIfRequired(() => lb_auto2.Text = obj.TrayNG1.ToString());
                lb_auto2_rate.InvokeIfRequired(() => lb_auto2_rate.Text = obj.TrayNG1Rate.ToString());

                lb_auto3.InvokeIfRequired(() => lb_auto3.Text = obj.TrayNG2.ToString());
                lb_auto3_rate.InvokeIfRequired(() => lb_auto3_rate.Text = obj.TrayNG2Rate.ToString());

                lb_fix1.InvokeIfRequired(() => lb_fix1.Text = obj.Tray_Cache1.ToString());
                lb_fix1_rate.InvokeIfRequired(() => lb_fix1_rate.Text = obj.Tray_Cache1Rate.ToString());

                lb_fix2.InvokeIfRequired(() => lb_fix2.Text = obj.Tray_Cache2.ToString());
                lb_fix2_rate.InvokeIfRequired(() => lb_fix2_rate.Text = obj.Tray_Cache2Rate.ToString());

                lb_fix3.InvokeIfRequired(() => lb_fix3.Text = obj.Tray_Cache3.ToString());
                lb_fix3_rate.InvokeIfRequired(() => lb_fix3_rate.Text = obj.Tray_Cache3Rate.ToString());
            }
            catch (Exception ex)
            {
                 
            }

        }

        private void Instance_JameRateTextChanged(string obj)
        {
            lb_jam_rate.InvokeIfRequired(() => lb_jam_rate.Text = obj);
        }

        private void CounterForm_FormClosing(object sender, FormClosingEventArgs e)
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
}
