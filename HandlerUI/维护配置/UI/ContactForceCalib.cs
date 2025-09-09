using EW.Hanlder.Common.Commons;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI.维护配置.UI
{
    public partial class ContactForceCalib : Form
    {
        public static ContactForceCalib Instance { get { return _instance; } }
        private static readonly ContactForceCalib _instance = new ContactForceCalib();
        private ContactForceCalib()
        {
            InitializeComponent();
        }

        private void ContactForceCalib_FormClosing(object sender, FormClosingEventArgs e)
        {
            Hide();
            e.Cancel = true;
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBoxKeyPressHelper.Instance.TextBox_NumberKeyPress(sender, e);
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBoxKeyPressHelper.Instance.TextBox_DecimalKeyPress(sender, e);
        }
    }
}
