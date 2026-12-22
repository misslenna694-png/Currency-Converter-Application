using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Currency_Converter_Application.Models;
using Currency_Converter_Application.Services;

namespace Currency_Converter_Application.Forms
{
    public partial class AnalysisForm : Form
    {

        private class ChartPanel : Panel
        {
            public ChartPanel()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }
        }

        private CurrencyService service;

        private Panel content;
        private Label lblTitle, lblCurrency, lblFrom, lblTo;
        private ComboBox cmbCurrency, cmbFrom, cmbTo;
        private Button btnAnalyze;
        private ChartPanel chartPanel;
        private ChartPanel pnlStats;
        private TableLayoutPanel tblControls;
        private System.Windows.Forms.Timer layoutTimer;

        private string statsText = "";

        private List<DateTime> chartDates = new List<DateTime>();
        private List<decimal> chartValues = new List<decimal>();

        private string selectedCurrency = "ILS";

        private readonly Color navy = Color.FromArgb(31, 58, 95);
        private readonly Color blue = Color.FromArgb(46, 109, 164);

        public AnalysisForm()
        {

            CultureInfo englishCulture =
                (CultureInfo)CultureInfo.GetCultureInfo("en-US").Clone();
            englishCulture.DateTimeFormat.Calendar = new GregorianCalendar();

            Thread.CurrentThread.CurrentCulture = englishCulture;
            Thread.CurrentThread.CurrentUICulture = englishCulture;
            CultureInfo.DefaultThreadCurrentCulture = englishCulture;
            CultureInfo.DefaultThreadCurrentUICulture = englishCulture;

            BuildInterface();

            try
            {
                service = new CurrencyService();
                LoadCurrencies();
                AnalyzeClick(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "تعذر تحميل بيانات العملات:\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BuildInterface()
        {
            AutoScaleMode = AutoScaleMode.None;
            Text = "Currency Converter Application";
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9);
            RightToLeft = RightToLeft.Yes;
            Dock = DockStyle.Fill;
            AutoScroll = true;
            AutoScrollMinSize = new Size(0, 400);

            lblTitle = new Label
            {
                Text = "التحليل التاريخي مقابل الدولار",
                Font = new Font("Segoe UI", 15),
                ForeColor = navy,
                Dock = DockStyle.Top,
                Height = 40,
                RightToLeft = RightToLeft.Yes,
                TextAlign = ContentAlignment.MiddleLeft
            };

            lblFrom = CreateLabel("من تاريخ");
            lblTo = CreateLabel("إلى تاريخ");
            lblCurrency = CreateLabel("العملة");

            cmbFrom = CreateDateCombo();
            cmbTo = CreateDateCombo();

            cmbCurrency = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = new Padding(3, 7, 3, 3),
                RightToLeft = RightToLeft.Yes
            };

          
            btnAnalyze = new Button
            {
                Text = "عرض الرسم",
                BackColor = blue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Width = 110,
                Height = 26,
                Anchor = AnchorStyles.None,
                Margin = new Padding(3),
                RightToLeft = RightToLeft.Yes
            };
            btnAnalyze.FlatAppearance.BorderSize = 0;
            btnAnalyze.FlatAppearance.MouseOverBackColor = navy;
            btnAnalyze.Click += AnalyzeClick;



            tblControls = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 76,
                ColumnCount = 5,
                RowCount = 2,
                RightToLeft = RightToLeft.Yes
            };
           
            tblControls.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 66));
            tblControls.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
            tblControls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tblControls.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70));
            tblControls.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            tblControls.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            tblControls.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));


            tblControls.Controls.Add(lblFrom, 0, 0);
            tblControls.Controls.Add(cmbFrom, 1, 0);
            tblControls.Controls.Add(lblCurrency, 3, 0);
            tblControls.Controls.Add(cmbCurrency, 4, 0);


            tblControls.Controls.Add(lblTo, 0, 1);
            tblControls.Controls.Add(cmbTo, 1, 1);
            tblControls.Controls.Add(btnAnalyze, 4, 1);


          
            pnlStats = new ChartPanel
            {
                Dock = DockStyle.Bottom,
                Height = 36,
                BackColor = Color.White
            };
            pnlStats.Paint += DrawStats;

          
            chartPanel = new ChartPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            chartPanel.Paint += DrawChart;

            content = new Panel
            {
                BackColor = Color.White,
                RightToLeft = RightToLeft.Yes
            };
            content.Controls.Add(chartPanel);
            content.Controls.Add(pnlStats);
            content.Controls.Add(tblControls);
            content.Controls.Add(lblTitle);

            Controls.Add(content);

            Resize += (s, e) => LayoutContent();
            ParentChanged += (s, e) => LayoutContent();
            VisibleChanged += (s, e) => LayoutContent();


            layoutTimer = new System.Windows.Forms.Timer { Interval = 250 };
            layoutTimer.Tick += (s, e) => LayoutContent();
            layoutTimer.Start();
            Disposed += (s, e) => layoutTimer.Dispose();

            LayoutContent();
        }


        private int GetHiddenRight()
        {
            if (!IsHandleCreated || Parent == null)
                return 0;

            Rectangle mine = RectangleToScreen(ClientRectangle);
            int hidden = 0;

            Control p = Parent;
            while (p != null && p.Parent != null)
            {
                foreach (Control sibling in p.Parent.Controls)
                {
                    if (sibling == p || !sibling.Visible)
                        continue;

                    if (sibling.Dock != DockStyle.Left && sibling.Dock != DockStyle.Right)
                        continue;

                    Rectangle r = sibling.Parent.RectangleToScreen(sibling.Bounds);


                    if (r.Left + r.Width / 2 > mine.Left + mine.Width / 2)
                        hidden = Math.Max(hidden, Math.Max(0, mine.Right - r.Left));
                }
                p = p.Parent;
            }

            return Math.Min(hidden, Math.Max(0, ClientSize.Width - 300));
        }


        private void LayoutContent()
        {
            if (content == null)
                return;

            int visibleWidth = ClientSize.Width - GetHiddenRight();

            int w = Math.Max(520, Math.Min(720, visibleWidth - 40));
            int h = Math.Max(380, Math.Min(460, ClientSize.Height - 20));
            int x = Math.Max(0, visibleWidth - w - 20);

            if (content.Left != x || content.Top != 10 ||
                content.Width != w || content.Height != h)
            {
                content.SetBounds(x, 10, w, h);
            }
        }

        private Label CreateLabel(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.Yes,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }


        private ComboBox CreateDateCombo()
        {
            var cmb = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FormattingEnabled = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = new Padding(3, 7, 3, 3),
                RightToLeft = RightToLeft.No
            };
            cmb.Format += (s, e) =>
            {
                if (e.ListItem is DateTime)
                    e.Value = ((DateTime)e.ListItem).ToString(
                        "dd-MM-yyyy", CultureInfo.InvariantCulture);
            };
            return cmb;
        }

        private void LoadCurrencies()
        {
            if (service == null)
                return;

            ExchangeData latest = service.GetLatestData();

            if (latest == null || latest.Rates == null)
                return;

            cmbCurrency.Items.Clear();

            foreach (string code in latest.Rates.Keys.Where(x => x != "USD").OrderBy(x => x))
                cmbCurrency.Items.Add(code);

            if (cmbCurrency.Items.Contains("ILS"))
                cmbCurrency.SelectedItem = "ILS";
            else if (cmbCurrency.Items.Count > 0)
                cmbCurrency.SelectedIndex = 0;

        
            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            foreach (string date in service.GetAvailableDates())
            {
                DateTime d;
                if (DateTime.TryParseExact(
                    date, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out d))
                {
                    cmbFrom.Items.Add(d.Date);
                    cmbTo.Items.Add(d.Date);
                }
            }

            if (cmbFrom.Items.Count == 0)
                return;


            SelectDate(cmbFrom, new DateTime(2026, 12, 1), 0);
            SelectDate(cmbTo, new DateTime(2026, 12, 5), cmbTo.Items.Count - 1);
        }

        private void SelectDate(ComboBox cmb, DateTime wanted, int fallbackIndex)
        {
            int index = cmb.Items.IndexOf(wanted.Date);
            cmb.SelectedIndex = index >= 0 ? index : fallbackIndex;
        }

        private void SetStats(string text)
        {
            statsText = text;
            pnlStats.Invalidate();
        }

        private void AnalyzeClick(object sender, EventArgs e)
        {
            if (service == null)
                return;

            if (cmbCurrency.SelectedItem == null)
            {
                MessageBox.Show("اختر العملة أولاً.");
                return;
            }

            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                MessageBox.Show("اختر تاريخ البداية وتاريخ النهاية.");
                return;
            }

            DateTime from = (DateTime)cmbFrom.SelectedItem;
            DateTime to = (DateTime)cmbTo.SelectedItem;

            if (from > to)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية.");
                return;
            }

            selectedCurrency = cmbCurrency.SelectedItem.ToString();

            chartDates.Clear();
            chartValues.Clear();

            foreach (string date in service.GetAvailableDates())
            {
                DateTime currentDate;

                if (!DateTime.TryParseExact(
                    date, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out currentDate))
                    continue;

                if (currentDate.Date < from || currentDate.Date > to)
                    continue;

                ExchangeData data = service.GetDataByDate(date);

                if (data == null || data.Rates == null)
                    continue;

                if (!data.Rates.ContainsKey(selectedCurrency))
                    continue;

                chartDates.Add(currentDate);
                chartValues.Add(data.Rates[selectedCurrency]);
            }

            if (chartValues.Count == 0)
            {
                SetStats("لا توجد بيانات متاحة للفترة المحددة.");
                chartPanel.Invalidate();
                return;
            }

            decimal min = chartValues.Min();
            decimal max = chartValues.Max();
            decimal avg = chartValues.Average();

            CultureInfo inv = CultureInfo.InvariantCulture;

            
            SetStats(
                "عدد الأيام: " + chartValues.Count +
                "   |   أدنى: " + min.ToString("0.0000", inv) +
                "   |   أعلى: " + max.ToString("0.0000", inv) +
                "   |   المتوسط: " + avg.ToString("0.0000", inv));

            chartPanel.Invalidate();
        }


        
        private void DrawStats(object sender, PaintEventArgs e)
        {
            using (Font statsFont = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            using (Brush brush = new SolidBrush(Color.FromArgb(30, 30, 30)))
            using (StringFormat sf = new StringFormat(StringFormatFlags.DirectionRightToLeft))
            {
                sf.Alignment = StringAlignment.Near;
                sf.LineAlignment = StringAlignment.Center;
                sf.SetDigitSubstitution(1033, StringDigitSubstitute.None);

                e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                e.Graphics.DrawString(statsText, statsFont, brush, pnlStats.ClientRectangle, sf);
            }
        }

        private void DrawChart(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle area = new Rectangle(
                50, 18,
                Math.Max(50, chartPanel.ClientSize.Width - 80),
                Math.Max(50, chartPanel.ClientSize.Height - 55));

            using (Font axisFont = new Font("Segoe UI", 8))
            using (Brush textBrush = new SolidBrush(navy))
            using (Pen gridPen = new Pen(Color.Gainsboro, 1))
            using (Pen linePen = new Pen(blue, 2.5f))
            using (Brush pointBrush = new SolidBrush(blue))
            {
                if (chartValues.Count == 0)
                {
                    g.DrawString(
                        "اختر العملة والفترة الزمنية ثم اضغط عرض الرسم",
                        axisFont, textBrush, area.Left, area.Top);
                    return;
                }

                decimal min = chartValues.Min();
                decimal max = chartValues.Max();

                decimal range = max - min;

                if (range == 0)
                    range = Math.Abs(max) * 0.1m;

                if (range == 0)
                    range = 1m;

                decimal lower = min - range * 0.1m;
                decimal upper = max + range * 0.1m;
                decimal displayRange = upper - lower;

             
                for (int i = 0; i <= 4; i++)
                {
                    int y = area.Bottom - i * area.Height / 4;

                    g.DrawLine(gridPen, area.Left, y, area.Right, y);

                    decimal value = lower + displayRange * i / 4;

                    g.DrawString(
                        value.ToString("0.00", CultureInfo.InvariantCulture),
                        axisFont, textBrush, 6, y - 8);
                }

                if (chartValues.Count == 1)
                {
                    float x = area.Left + area.Width / 2f;
                    float y = area.Bottom -
                        (float)((chartValues[0] - lower) / displayRange) * area.Height;

                    g.FillEllipse(pointBrush, x - 5, y - 5, 10, 10);
                    DrawDateLabel(g, axisFont, textBrush, chartDates[0], x, area.Bottom + 8);
                    return;
                }

                PointF[] points = new PointF[chartValues.Count];

                for (int i = 0; i < chartValues.Count; i++)
                {
                    float x = area.Left + (float)i * area.Width / (chartValues.Count - 1);

                    float y = area.Bottom -
                        (float)((chartValues[i] - lower) / displayRange) * area.Height;

                    points[i] = new PointF(x, y);
                }

                g.DrawLines(linePen, points);

                foreach (PointF point in points)
                    g.FillEllipse(pointBrush, point.X - 4, point.Y - 4, 8, 8);


                for (int i = 0; i < points.Length; i++)
                {
                    bool show = points.Length <= 10 || i == 0 || i == points.Length - 1;

                    if (show)
                        DrawDateLabel(g, axisFont, textBrush, chartDates[i], points[i].X, area.Bottom + 8);
                }
            }
        }
        
        private void DrawDateLabel(Graphics g, Font font, Brush brush, DateTime date, float x, float y)
        {
            string text = date.ToString("dd-MM", CultureInfo.InvariantCulture);
            SizeF size = g.MeasureString(text, font);
            g.DrawString(text, font, brush, x - size.Width / 2f, y);
        }
    }
}