using System;
using System.Windows.Forms;
using HandlerData.UIData;
using HandlerUI.品种设定.Control;

namespace HandlerUI.品种设定.UI
{
    public partial class CleanTray : Form
    {
        public static CleanTray Instance { get { return _instance; } }
        private static readonly CleanTray _instance = new CleanTray();
        private CleanTray()
        {
            InitializeComponent();
            trayType1.CleanTrayInit(false);
        }
     
        private void CleanTray_FormClosing(object sender, FormClosingEventArgs e)
        {
            Hide();
            e.Cancel = true;
        }

        public TrayTypeInfo GetCleanTrayData()
        {
            return trayType1.getTrayData();
        }

        public void SetCleanTrayData(TrayTypeInfo info)
        {
            trayType1.InitData(info);
        }
    }
}
