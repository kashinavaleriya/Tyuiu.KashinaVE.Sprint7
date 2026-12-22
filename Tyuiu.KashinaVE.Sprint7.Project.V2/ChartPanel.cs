using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2
{
    public class ChartPanel : Panel
    {
        private string chartTitle_KVE = "Диаграмма";
        private Dictionary<string, decimal> chartData_KVE = new();
        private Color barColor_KVE = Color.FromArgb(0, 103, 192);

        public ChartPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
            Padding = new Padding(16);
        }

        public void SetData(string title, Dictionary<string, decimal> data, Color? barColor = null)
        {
            chartTitle_KVE = title;
            chartData_KVE = data ?? new Dictionary<string, decimal>();
            if (barColor.HasValue)
                barColor_KVE = barColor.Value;

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (var borderPen = new Pen(Color.FromArgb(228, 231, 235), 1))
                g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);

            using (var titleFont = new Font("Segoe UI Semibold", 11F, FontStyle.Bold))
            using (var titleBrush = new SolidBrush(Color.FromArgb(24, 24, 27)))
                g.DrawString(chartTitle_KVE, titleFont, titleBrush, 16, 14);

            if (chartData_KVE == null || chartData_KVE.Count == 0 || chartData_KVE.Values.All(v => v == 0))
            {
                using var emptyFont = new Font("Segoe UI", 10F, FontStyle.Italic);
                using var emptyBrush = new SolidBrush(Color.FromArgb(120, 125, 135));
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("Нет данных для построения диаграммы", emptyFont, emptyBrush,
                    new RectangleF(16, 48, Width - 32, Height - 64), sf);
                return;
            }

            int leftMargin = 75, rightMargin = 24, topMargin = 54, bottomMargin = 56;
            int plotWidth = Width - leftMargin - rightMargin;
            int plotHeight = Height - topMargin - bottomMargin;
            if (plotWidth <= 40 || plotHeight <= 40) return;

            decimal maxVal = chartData_KVE.Values.Max();
            if (maxVal <= 0) maxVal = 1;

            using var gridPen = new Pen(Color.FromArgb(238, 240, 243), 1);
            using var axisPen = new Pen(Color.FromArgb(190, 195, 205), 1);
            using var labelFont = new Font("Segoe UI", 8.5F);
            using var labelBrush = new SolidBrush(Color.FromArgb(100, 105, 115));

            for (int i = 0; i <= 4; i++)
            {
                int y = topMargin + plotHeight - (int)((double)plotHeight * i / 4);
                g.DrawLine(i == 0 ? axisPen : gridPen, leftMargin, y, leftMargin + plotWidth, y);

                decimal val = maxVal * i / 4;
                string valText = val >= 1000 ? $"{val:N0}" : $"{val:N1}";
                var textSize = g.MeasureString(valText, labelFont);
                g.DrawString(valText, labelFont, labelBrush, leftMargin - textSize.Width - 8, y - textSize.Height / 2);
            }

            int count = chartData_KVE.Count;
            float slotWidth = (float)plotWidth / count;
            float barWidth = Math.Min(56f, slotWidth * 0.55f);

            using var barBrush = new SolidBrush(barColor_KVE);
            using var valFont = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            using var valBrush = new SolidBrush(Color.FromArgb(30, 35, 45));

            int index = 0;
            foreach (var kvp in chartData_KVE)
            {
                float ratio = (float)(kvp.Value / maxVal);
                int barHeight = Math.Max(2, (int)(plotHeight * ratio));
                float x = leftMargin + index * slotWidth + (slotWidth - barWidth) / 2f;
                float y = topMargin + plotHeight - barHeight;

                g.FillRectangle(barBrush, x, y, barWidth, barHeight);

                string topLabel = $"{kvp.Value:N0}";
                var topSize = g.MeasureString(topLabel, valFont);
                g.DrawString(topLabel, valFont, valBrush, x + (barWidth - topSize.Width) / 2f, y - topSize.Height - 3);

                var catRect = new RectangleF(leftMargin + index * slotWidth + 2, topMargin + plotHeight + 6, slotWidth - 4, bottomMargin - 10);
                var catFormat = new StringFormat { Alignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
                g.DrawString(kvp.Key, labelFont, labelBrush, catRect, catFormat);

                index++;
            }
        }
    }
}

