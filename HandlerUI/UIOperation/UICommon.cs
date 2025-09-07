using HandlerLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI.UIOperation
{
    public static class UICommon
    {
        private static readonly object _syncLock = new object();

        /// <summary>
        /// 加载到界面
        /// </summary>
        /// <param name="data"></param>
        /// <param name="container"></param>
        public static void LoadDataToControls(object data, System.Windows.Forms.Control container)
        {
            if (data == null || container == null) return;

            // 确保在UI线程执行
            if (container.InvokeRequired)
            {
                container.Invoke(new Action<object, Control>(SetControlValueFromProperty), data, container);
                return;
            }
            lock (_syncLock)
            {
                SetControlValueFromProperty(data, container);
            }
        }

        /// <summary>
        /// 保存数据 感觉代码也是不少
        /// </summary>
        /// <param name="data"></param>
        /// <param name="container"></param>
        public static void SaveDataFromControls(object data, System.Windows.Forms.Control container)
        {
            if (data == null) return;

            if (container.InvokeRequired)
            {
                container.Invoke(new Action<object, Control>(SetPropertyValueFromControl), data, container);
                return;
            }
            lock (_syncLock)
            {
                SetPropertyValueFromControl(data, container);
            }
        }

        /// <summary>
        /// 从属性设置控件值（用于加载数据）
        /// </summary>
        private static void SetControlValueFromProperty(object data, System.Windows.Forms.Control container)
        {
            try
            {
                foreach (System.Windows.Forms.Control ctrl in container.Controls)
                {
                    if (ctrl is TextBox textBox && textBox.Tag is string textBoxPropName)
                    {
                        PropertyInfo prop = data.GetType().GetProperty(textBoxPropName);
                        if (prop != null)
                        {
                            textBox.Text = prop.GetValue(data)?.ToString() ?? "";
                        }
                    }
                    else if (ctrl is Label label && label.Tag is string labelPropName)
                    {
                        PropertyInfo prop = data.GetType().GetProperty(labelPropName);
                        if (prop != null)
                        {
                            label.Text = prop.GetValue(data)?.ToString() ?? "";
                        }
                    }
                    else if (ctrl is CheckBox checkBox && checkBox.Tag is string checkBoxPropName)
                    {
                        PropertyInfo prop = data.GetType().GetProperty(checkBoxPropName);
                        if (prop != null)
                        {
                            checkBox.Checked = (bool)prop.GetValue(data);
                        }
                    }
                    else if (ctrl is ComboBox comboBox && comboBox.Tag is string comboBoxPropName)
                    {
                        PropertyInfo prop = data.GetType().GetProperty(comboBoxPropName);
                        if (prop != null)
                        {
                            comboBox.SelectedIndex = (int)prop.GetValue(data);
                        }
                        else if (prop == null)
                        {
                            System.Reflection.FieldInfo field = data.GetType().GetField(comboBoxPropName);
                            if (field != null && field.FieldType.IsEnum)
                            {
                                object value = field.GetValue(data);
                                comboBox.SelectedIndex = (int)value;
                            }
                        }
                    }
                    else if (ctrl.HasChildren)
                    {
                        SetControlValueFromProperty(data, ctrl);
                    }
                }
            }
            catch (Exception ex )
            {
                HLog.Instance.WriteLogUI_Error("UICommon SetControlValueFromProperty 异常",ex);
            }
            
        }

        /// <summary>
        /// 从控件值设置属性（用于保存数据）
        /// </summary> 
        private static void SetPropertyValueFromControl(object data, System.Windows.Forms.Control container)
        {
            try
            {
                foreach (System.Windows.Forms.Control ctrl in container.Controls)
                {
                    if (ctrl is TextBox textBox && textBox.Tag is string textBoxPropName)
                    {
                        System.Reflection.PropertyInfo prop = data.GetType().GetProperty(textBoxPropName);
                        if (prop != null)
                        {
                            try
                            {
                                if (prop.PropertyType == typeof(string))
                                {
                                    prop.SetValue(data, textBox.Text);
                                }
                                else if (prop.PropertyType == typeof(int))
                                {
                                    if (int.TryParse(textBox.Text, out int intValue))
                                    {
                                        prop.SetValue(data, intValue);
                                    }
                                }
                                else if (prop.PropertyType == typeof(double))
                                {
                                    if (double.TryParse(textBox.Text, out double doubleValue))
                                    {
                                        prop.SetValue(data, doubleValue);
                                    }
                                }
                                else if (prop.PropertyType == typeof(decimal))
                                {
                                    if (decimal.TryParse(textBox.Text, out decimal decimalValue))
                                    {
                                        prop.SetValue(data, decimalValue);
                                    }
                                }
                                else if (prop.PropertyType == typeof(ushort))
                                {
                                    if (ushort.TryParse(textBox.Text, out ushort ushortValue))
                                    {
                                        prop.SetValue(data, ushortValue);
                                    }
                                }
                            }
                            catch
                            {
                            }
                        }
                    }
                    else if(ctrl is Label label && label.Tag is string labelPropName)
                    {
                        System.Reflection.PropertyInfo prop = data.GetType().GetProperty(labelPropName);
                        if (prop != null)
                        {
                            try
                            {
                                if (prop.PropertyType == typeof(string))
                                {
                                    prop.SetValue(data, label.Text);
                                }
                                else if (prop.PropertyType == typeof(int))
                                {
                                    if (int.TryParse(label.Text, out int intValue))
                                    {
                                        prop.SetValue(data, intValue);
                                    }
                                }
                                else if (prop.PropertyType == typeof(double))
                                {
                                    if (double.TryParse(label.Text, out double doubleValue))
                                    {
                                        prop.SetValue(data, doubleValue);
                                    }
                                }
                                else if (prop.PropertyType == typeof(decimal))
                                {
                                    if (decimal.TryParse(label.Text, out decimal decimalValue))
                                    {
                                        prop.SetValue(data, decimalValue);
                                    }
                                }
                            }
                            catch
                            {
                            }
                        }
                    }
                    else if (ctrl is CheckBox checkBox && checkBox.Tag is string checkBoxPropName)
                    {
                        System.Reflection.PropertyInfo prop = data.GetType().GetProperty(checkBoxPropName);
                        if (prop != null && prop.PropertyType == typeof(bool))
                        {
                            prop.SetValue(data, checkBox.Checked);
                        }
                    }
                    else if (ctrl is ComboBox comboBox && comboBox.Tag is string comboBoxPropName)
                    {
                        System.Reflection.PropertyInfo prop = data.GetType().GetProperty(comboBoxPropName);
                        if (prop != null && prop.PropertyType == typeof(int))
                        {
                            prop.SetValue(data, comboBox.SelectedIndex);
                        }
                        else if (prop != null && prop.PropertyType.IsEnum)//处理枚举
                        {
                            prop.SetValue(data, comboBox.SelectedIndex);
                        }
                        else if (prop == null)//处理枚举
                        {
                            System.Reflection.FieldInfo field = data.GetType().GetField(comboBoxPropName);
                            if (field != null && field.FieldType.IsEnum)
                            {
                                object valueSet = Enum.ToObject(field.FieldType, comboBox.SelectedIndex);
                                data.GetType().GetField(comboBoxPropName).SetValue(data, valueSet);
                            }
                        }
                    }
                    else if (ctrl.HasChildren)
                    {
                        SetPropertyValueFromControl(data, ctrl);
                    }
                }
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLogUI_Error("UICommon SetPropertyValueFromControl 异常", ex);
            }
        }
    }
} 
