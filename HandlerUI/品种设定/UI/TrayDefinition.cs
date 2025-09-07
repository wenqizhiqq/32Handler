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
    public partial class TrayDefinition : Form
    {
        public static TrayDefinition Instance { get { return _instance; } }
        private static readonly TrayDefinition _instance = new TrayDefinition();
        private TrayDefinition()
        {
            InitializeComponent();
        }
        public void RegisterVarietylChanged(Action<Action> subscribe)
        {
            trayDefinitionView1.RegisterVarietylChanged(subscribe);
        }
        private void TrayDefinition_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }
    }
}
