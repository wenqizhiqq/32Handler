using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HandlerUI.温度设定.Control;
namespace HandlerUI.温度设定.UI
{
    public partial class TempSetting : Form
    {
        public static TempSetting Instance { get { return _instance; } }
        private static readonly TempSetting _instance = new TempSetting();
        private TempSetting()
        {
            InitializeComponent();
        }

        private void TempSetting_FormClosing(object sender, FormClosingEventArgs e)
        {
            Hide();
            e.Cancel = true;
        }
    }
}
