using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI.单元设定.UI
{
    public partial class TrayConvey : Form
    {
        public static TrayConvey Instance { get { return _instance; } }
        private static readonly TrayConvey _instance = new TrayConvey();
        private TrayConvey()
        {
            InitializeComponent();
        }

        private void TrayConvey_FormClosing(object sender, FormClosingEventArgs e)
        {
            Hide();
            e.Cancel = true;
        }
    }
}
