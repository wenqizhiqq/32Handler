using HandlerUI.品种设定.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI.诊断.UI
{
    public partial class Diagnosis : Form
    {
        public static Diagnosis Instance { get { return _instance; } }
        private static readonly Diagnosis _instance = new Diagnosis();
        public Diagnosis()
        {
            InitializeComponent();
        }

        private void Diagnosis_FormClosing(object sender, FormClosingEventArgs e)
        {
            Hide();
            e.Cancel = true;
        }
    }
}
