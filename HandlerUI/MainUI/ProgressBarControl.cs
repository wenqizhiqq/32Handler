
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerUI
{
	public partial class ProgressBarControl : UserControl
	{
		private int val;//进度值
		private Color _PBackgroundColor = Color.FromArgb(217, 218, 219);//初始化颜色
		private Color _PForegroundColor = Color.Green;

		public ProgressBarControl()
		{
			InitializeComponent();
		}

		/// <summary>
		/// 背景色
		/// </summary>
		public Color pBackgroundColor
		{
			get
			{
				return _PBackgroundColor;
			}
			set
			{
				_PBackgroundColor = value;
				this.BackColor = _PBackgroundColor;
			}
		}
		/// <summary>
		/// 前景色
		/// </summary>
		public Color pForegroundColor
		{
			get
			{
				return _PForegroundColor;
			}
			set
			{
				_PForegroundColor = value;
			}
		}
		/// <summary>
		/// 当前值
		/// </summary>
		public int Value
		{
			get
			{
				return val;
			}
			set
			{
				val = value;
				Invalidate();
			}
		}
		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics g = e.Graphics;
			SolidBrush brush = new SolidBrush(_PForegroundColor);
			float percent = val / 100f;
			Rectangle rect = ClientRectangle;
			rect.Width = (int)(rect.Width * percent);
			rect.Height = Height;
			g.FillRectangle(brush, rect);
			string text = (string.IsNullOrEmpty(Text) ? "" : Text + " ") + val.ToString() + "%";
			var size = g.MeasureString(text, Font);
			float x = Width / 2 - size.Width / 2;
			float y = Height / 2 - size.Height / 2;
			g.DrawString(text, Font, new SolidBrush(ForeColor), x, y);
			brush.Dispose();
			g.Dispose();
		}
	}
}
