using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI.状态显示.UI
{
    public partial class LoadRegion : Form
    {
        public static LoadRegion Instance { get { return _instance; } }
        private static readonly LoadRegion _instance = new LoadRegion();
        private LoadRegion()
        {
            InitializeComponent();
        }
        public new void Show()
        {
            loadRegionView1.UpdateTrayName();
            base.Show();
        }
        private void LoadRegion_FormClosing(object sender, FormClosingEventArgs e)
        {
            Hide();
            e.Cancel = true;
        }
    }
}
