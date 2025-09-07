using HandlerUI.品种设定.Control;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI.品种设定.UI
{
    public partial class TestClean : Form
    {
        public static TestClean Instance { get { return _instance; } }
        private static readonly TestClean _instance = new TestClean();
        private TestClean()
        {
            InitializeComponent();
        }
        public void RegisterVarietylChanged(Action<Action> subscribe)
        {
            testCleanView1.RegisterVarietylChanged(subscribe);
        }
        private void TestClean_FormClosing(object sender, FormClosingEventArgs e)
        {
            Hide();
            e.Cancel = true;
        }
    }
}
