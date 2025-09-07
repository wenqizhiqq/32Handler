using System.Windows.Forms;

namespace HandlerUI.单元设定.UI
{
    public partial class LoadULoadArm : Form
    {
        public static LoadULoadArm Instance { get { return _instance; } }
        private static readonly LoadULoadArm _instance = new LoadULoadArm();
        private LoadULoadArm()
        {
            InitializeComponent();
        }
        private void LoadULoadArm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Hide();
            e.Cancel = true;
        }
    }
}
