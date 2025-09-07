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
    public partial class ULoadRegion : Form
    {
        public static ULoadRegion Instance { get { return _instance; } }
        private static readonly ULoadRegion _instance = new ULoadRegion();
        private ULoadRegion()
        {
            InitializeComponent();
        }

        public new void Show()
        {
            uLoadRegionView1.IsUpdate();
            base.Show();
        }
        private void LoadRegion_FormClosing(object sender, FormClosingEventArgs e)
        {
            Hide();
            e.Cancel = true;
        }
    }
}
