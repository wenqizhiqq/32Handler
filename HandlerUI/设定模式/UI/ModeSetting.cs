using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI.设定模式.UI
{
    public partial class ModeSetting : Form
    {
        public static ModeSetting Instance { get { return _instance; } }
        private static readonly ModeSetting _instance = new ModeSetting();
        public ModeSetting()
        {
            InitializeComponent();
        }

        private void ModeSetting_FormClosing(object sender, FormClosingEventArgs e)
        {
            Hide();
            e.Cancel = true;
        }
    }
}
