using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI.单元设定.UI
{
    public partial class TestArmSet : Form
    {
        public static TestArmSet Instance { get { return _instance; } }
        private static readonly TestArmSet _instance = new TestArmSet();
        private TestArmSet()
        {
            InitializeComponent();
        }
        private void TestArmSet_FormClosing(object sender, FormClosingEventArgs e)
        {
            Hide();
            e.Cancel = true;
        }






    }
}
