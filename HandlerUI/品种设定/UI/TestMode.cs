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
    public partial class TestMode : Form
    {
        public static TestMode Instance { get { return _instance; } }
        private static readonly TestMode _instance = new TestMode();
        private TestMode()
        {
            InitializeComponent();
        }
        public void RegisterTestChannelChanged(Action action)
        {
            testModeView1.RegisterTestChannelChanged(action);
        }
        public void RegisterVarietylChanged(Action<Action> subscribe)
        {
            testModeView1.RegisterVarietylChanged(subscribe);
        }
        private void TestMode_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }
    }
}
