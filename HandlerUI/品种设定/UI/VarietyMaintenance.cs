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
    public partial class VarietyMaintenance : Form
    {
        public static VarietyMaintenance Instance { get { return _instance; } }
        private static readonly VarietyMaintenance _instance = new VarietyMaintenance();
        private VarietyMaintenance()
        {
            InitializeComponent();
        }
        public new void Show()
        {
            varietyMaintenanceView1.UpdateAllVarietyName();
            base.Show();
        }
        public void UpdateAllVarietyName()
        {
            varietyMaintenanceView1.UpdateAllVarietyName();
        }
        public void SetVarietyChangeCallBack(Action<List<string>> action)
        {
            varietyMaintenanceView1.VarietyNameChanged += action;
          
        }
        private void VarietyMaintenance_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }
    }
}
