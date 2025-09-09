using System;
using System.Windows.Forms;

namespace HandlerUI.品种设定.UI
{
    public partial class TestArm : Form
    {
        public static TestArm Instance { get { return _instance; } }
        private static readonly TestArm _instance = new TestArm();
        private TestArm()
        {
            InitializeComponent();
        }
        public void RegisterVarietylChanged(Action<Action> subscribe)
        {
            testArmView1.RegisterVarietylChanged(subscribe);
        }
        private void TestArm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }

     
    }
}
