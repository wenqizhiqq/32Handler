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
    public partial class TestRegion : Form
    {
        public static TestRegion Instance { get { return _instance; } }
        private static readonly TestRegion _instance = new TestRegion();
        private TestRegion()
        {
            InitializeComponent();
        }

        private void TestRegion_FormClosing(object sender, FormClosingEventArgs e)
        {
            Hide();
            e.Cancel = true;
        }
    }
}
