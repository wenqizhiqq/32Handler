using System.Windows.Forms;

namespace HandlerUI.品种设定.UI
{
    public partial class TestInterface : Form
    {
        public static TestInterface Instance { get { return _instance; } }
        private static readonly TestInterface _instance = new TestInterface();
        private TestInterface()
        {
            InitializeComponent();
        }

        private void TestInterface_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }
    }
}
