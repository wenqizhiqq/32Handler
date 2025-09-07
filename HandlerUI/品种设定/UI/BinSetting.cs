using System;
using System.Windows.Forms;

namespace HandlerUI.品种设定.UI
{
    public partial class BinSetting : Form
    {
        public static BinSetting Instance { get { return _instance; } }
        private static readonly BinSetting _instance = new BinSetting();
        private BinSetting()
        {
            InitializeComponent();
        }
        public void RegisterVarietylChanged(Action<Action> subscribe)
        {
            binSettingView1.RegisterVarietylChanged(subscribe);
        }
        private void BinSetting_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }
    }
}
