using System.Windows.Forms;

namespace HandlerUI.品种设定.UI
{
    public partial class BinYieldCardControl : Form
    {
        public static BinYieldCardControl Instance { get { return _instance; } }
        private static readonly BinYieldCardControl _instance = new BinYieldCardControl();
        private BinYieldCardControl()
        {
            InitializeComponent(); 
            this.Controls.Add(_instance);
        }

        private void BinYieldCardControl_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }
    }
}
