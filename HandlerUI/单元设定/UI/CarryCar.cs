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
    public partial class CarryCar : Form
    {
        public static CarryCar Instance { get { return _instance; } }
        private static readonly CarryCar _instance = new CarryCar();
        private CarryCar()
        {
            InitializeComponent();
        }

        private void CarryCar_FormClosing(object sender, FormClosingEventArgs e)
        {
            Hide();
            e.Cancel = true;
        }
    }
}
