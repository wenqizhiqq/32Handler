using HandlerData.Materials;
using HandlerData.Trays;
using HandlerLog;
using System;
using System.Windows.Forms;

namespace HandlerUI
{
    public partial class TrayStatus : UserControl, NLanguage.ILangChanged
    {
        public string _TrayName { get; set; }

        private object _MaterialsSource { get; set; }
        public TrayStatus()
        {
            InitializeComponent();
            NLanguage.LanguageHelper.Instance.AddControl(this);
        }
       
        public void SetMaterialsSource(object materialsSource,string trayName)
        {
            if (materialsSource != null && materialsSource is AbstractTray) 
            { 
                _MaterialsSource = materialsSource;
                label_TrayName.Text = trayName;
                _TrayName = trayName;
                ((AbstractTray)_MaterialsSource).RegisterMaterialsChanged(OnUpdateMaterialsStatus);
                OnUpdateMaterialsStatus();
            }
        }
        public void SetLanguage(string lang)
        {
            NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.MainUI", this);
        }

        private string GetResxString(string key)
        {
            return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(),
                "Language.MainUI", GetType().Name, key);
        }

        public void OnUpdateMaterialsStatus()
        {
            if (label_data.InvokeRequired)
            {
                label_data.BeginInvoke(new Action(OnUpdateMaterialsStatus));
                return;
            }
            try
            {
                short materialNum = 0;
                
                Material[,] materials = ((AbstractTray)_MaterialsSource)._Materials;
                int row = materials.GetLength(0);
                int col = materials.GetLength(1);
                for (int i = 0; i < row; i++)
                {
                    for (int j = 0; j < col; j++)
                    {
                        if (materials[i, j] != null)
                        {
                            materialNum++;
                        }
                    }
                }
                double percentage = (double)materialNum / (row * col) * 100;
                label_data.Text = $"{percentage:F2}%\n" + materialNum.ToString() + "\n" + $"({row * col})";
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error($"主界面 TrayStatus {_TrayName}料盘 更新状态失败", ex);
            }
        }
    }
}
