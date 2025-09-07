using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EW.Hanlder.Common.DataGridViews
{
    public class DataGridViewHelpers
    {

        public DataGridViewHelpers()
        {
        }
        public void InitializeDataGrid(DataGridView dataGridView, bool flg = false, int height = 30, float emSize = 9f)
        {
            try
            {
                var gridFont = new Font("Microsoft YaHei", emSize, FontStyle.Bold);

                dataGridView.AutoGenerateColumns = false;
                dataGridView.RowHeadersVisible = false;
                dataGridView.AllowUserToAddRows = false;
                dataGridView.AllowUserToDeleteRows = false;
                dataGridView.ReadOnly = true;
                dataGridView.MultiSelect = false;

                // 启用双缓冲
                typeof(DataGridView).GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.NonPublic)
                    .SetValue(dataGridView, true);

                // 创建共享的字体样式
                Font cellFont = new Font(dataGridView.Font.FontFamily, dataGridView.Font.Size, FontStyle.Regular);

                // 1. 先禁用所有选择高亮
                dataGridView.DefaultCellStyle.SelectionBackColor = Color.Transparent;
                dataGridView.DefaultCellStyle.SelectionForeColor = dataGridView.DefaultCellStyle.ForeColor;

                // 2. 设置基础样式（使用新的对象，避免引用问题）
                DataGridViewCellStyle defaultCellStyle = new DataGridViewCellStyle
                {
                    ForeColor = Color.FromArgb(80, 160, 255),
                    BackColor = Color.LightBlue,
                    Font = flg ? gridFont : cellFont,
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    WrapMode = flg ? DataGridViewTriState.True : DataGridViewTriState.False,
                    // 明确设置选择颜色为透明
                    SelectionBackColor = Color.Transparent,
                    SelectionForeColor = Color.FromArgb(80, 160, 255)
                };

                // 3. 应用默认样式
                dataGridView.DefaultCellStyle = defaultCellStyle;

                // 4. 设置交替行样式（确保选择颜色也被继承）
                DataGridViewCellStyle alternatingCellStyle = new DataGridViewCellStyle
                {
                    ForeColor = Color.FromArgb(80, 160, 255),
                    BackColor = Color.FromArgb(220, 240, 255),
                    Font = flg ? gridFont : cellFont,
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    WrapMode = flg ? DataGridViewTriState.True : DataGridViewTriState.False,
                    SelectionBackColor = Color.Transparent, // 明确设置透明
                    SelectionForeColor = Color.FromArgb(80, 160, 255)
                };
                dataGridView.AlternatingRowsDefaultCellStyle = alternatingCellStyle;

                // 5. 设置列标题样式
                DataGridViewCellStyle headerStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(80, 160, 255),
                    ForeColor = Color.White,
                    Font = flg ? gridFont : cellFont,
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    WrapMode = flg ? DataGridViewTriState.True : DataGridViewTriState.False,
                    SelectionBackColor = Color.FromArgb(80, 160, 255), // 标题选择颜色
                    SelectionForeColor = Color.White
                };
                dataGridView.ColumnHeadersDefaultCellStyle = headerStyle;

                // 6. 设置行高
                dataGridView.RowTemplate.Height = height;
                dataGridView.ColumnHeadersHeight = height;

                // 7. 设置SunnyUI特定属性（如果适用）
                SetSunnyUIOptimizations(dataGridView);

                // 8. 确保所有列都继承正确的样式
                foreach (DataGridViewColumn column in dataGridView.Columns)
                {
                    column.DefaultCellStyle = new DataGridViewCellStyle(defaultCellStyle)
                    {
                        // 确保每个列的选择颜色都是透明的
                        SelectionBackColor = Color.Transparent,
                        SelectionForeColor = defaultCellStyle.ForeColor
                    };
                }

                // 9. 添加事件处理以防止选择高亮
                dataGridView.SelectionChanged += (sender, e) =>
                {
                    dataGridView.ClearSelection();
                };

                dataGridView.CellClick += (sender, e) =>
                {
                    dataGridView.ClearSelection();
                };

                // 10. 立即清除任何可能的选择
                dataGridView.ClearSelection();
            }
            catch (Exception ex)
            { 
            }
        }

        /// <summary>
        /// SunnyUI控件特定优化设置
        /// </summary>
        private void SetSunnyUIOptimizations(DataGridView dataGridView)
        {
            try
            {
                // 通过反射设置SunnyUI特有属性
                var sunnyUIProperties = dataGridView.GetType().GetProperties();

                // 禁用SunnyUI的选择高亮
                SetPropertyIfExists(dataGridView, "SelectedColor", Color.Transparent);
                SetPropertyIfExists(dataGridView, "SelectedForeColor", dataGridView.DefaultCellStyle.ForeColor);

                // 设置网格线颜色
                SetPropertyIfExists(dataGridView, "GridColor", Color.LightGray);

                // 设置边框样式
                SetPropertyIfExists(dataGridView, "BorderStyle", BorderStyle.None);
            }
            catch (Exception ex)
            {
                // 记录错误但继续执行
                Console.WriteLine($"SunnyUI优化设置失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 安全设置属性（如果存在）
        /// </summary>
        private void SetPropertyIfExists(object obj, string propertyName, object value)
        {
            try
            {
                var property = obj.GetType().GetProperty(propertyName);
                if (property != null && property.CanWrite)
                {
                    property.SetValue(obj, value);
                }
            }
            catch
            {
                // 忽略设置失败
            }
        }

        public void InitializeDataGridBak(DataGridView dataGridView, bool flg = false, int height = 30, float emSize = 9f)
        {
            try
            {
                var gridFont = new Font("Microsoft YaHei", emSize, FontStyle.Bold);

                dataGridView.AutoGenerateColumns = false;
                dataGridView.RowHeadersVisible = false;
                dataGridView.AllowUserToAddRows = false;
                dataGridView.AllowUserToDeleteRows = false;
                //dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; // 自动调整行高
                dataGridView.ReadOnly = true;
                dataGridView.MultiSelect = false;

                typeof(DataGridView).GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.NonPublic)
                    .SetValue(dataGridView, true);


                // 创建共享的字体样式（减少重复创建对象）
                Font cellFont = new Font(dataGridView.Font.FontFamily, dataGridView.Font.Size, FontStyle.Regular);

                // 设置默认单元格样式
                DataGridViewCellStyle defaultCellStyle = new DataGridViewCellStyle
                {
                    ForeColor = Color.FromArgb(80, 160, 255),
                    BackColor = Color.LightBlue,
                    Font = flg == true ? gridFont : cellFont,
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    WrapMode = DataGridViewTriState.True // 启用自动换行
                };
                dataGridView.DefaultCellStyle = defaultCellStyle;

                // 设置交替行样式
                DataGridViewCellStyle alternatingCellStyle = new DataGridViewCellStyle(defaultCellStyle)
                {
                    BackColor = Color.FromArgb(220, 240, 255) // 更浅的蓝色作为交替行
                };
                dataGridView.AlternatingRowsDefaultCellStyle = alternatingCellStyle;

                // 设置选中行样式
                //DataGridViewCellStyle selectedCellStyle = new DataGridViewCellStyle(defaultCellStyle)
                //{
                //    SelectionForeColor = Color.FromArgb(80, 160, 255),
                //    SelectionBackColor = Color.FromArgb(180, 220, 255) // 更深的蓝色作为选中背景
                //};
                //dataGridView.RowsDefaultCellStyle = selectedCellStyle;

                // 禁用单元格选择高亮
                dataGridView.DefaultCellStyle.SelectionBackColor = dataGridView.DefaultCellStyle.BackColor;
                //dataGridView.DefaultCellStyle.SelectionForeColor = dataGridView.DefaultCellStyle.ForeColor;

                // 设置列标题样式
                dataGridView.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(80, 160, 255),
                    ForeColor = Color.White,
                    Font = flg == true ? gridFont : cellFont,
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    WrapMode = DataGridViewTriState.True
                };

                // 设置行高和列宽自适应
                dataGridView.RowTemplate.Height = height;
                dataGridView.ColumnHeadersHeight = height;
                //dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // 启用单元格自动换行
                foreach (DataGridViewColumn column in dataGridView.Columns)
                {
                    column.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                }
            }
            catch (Exception ex)
            {
            }
        }

    }
}
