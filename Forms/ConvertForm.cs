using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Currency_Converter_Application.Services;
using Currency_Converter_Application.Models;

namespace Currency_Converter_Application.Forms
{
    public static class FavoritesStore
    {
        public static readonly List<Tuple<string, string>> Pairs =
            new List<Tuple<string, string>>();

        public static bool Add(string from, string to)
        {
            foreach (var pair in Pairs)
            {
                if (pair.Item1 == from && pair.Item2 == to)
                    return false;
            }

            Pairs.Add(Tuple.Create(from, to));
            return true;
        }
    }

    public class ConvertForm : Form
    {
        private readonly CurrencyService currencyService;
        private ExchangeData latestData;

        private ComboBox cmbFrom;
        private ComboBox cmbTo;
        private TextBox txtAmount;
        private TextBox txtResult;
        private Label lblRate;
        private Label lblLatest;

        public ConvertForm(CurrencyService service)
        {
            if (service == null)
                throw new ArgumentNullException("service");

            currencyService = service;
            latestData = currencyService.GetLatestData();

            if (latestData == null || latestData.Rates == null)
                throw new InvalidOperationException(
                    "لا توجد بيانات أسعار عملات متاحة.");

            BuildUI();
            LoadCurrencies();
            Calculate(false);
        }

        public void SetCurrencyPair(string from, string to)
        {
            if (cmbFrom.Items.Contains(from) &&
                cmbTo.Items.Contains(to))
            {
                cmbFrom.SelectedItem = from;
                cmbTo.SelectedItem = to;

                Calculate(false);
            }
            else
            {
                MessageBox.Show(
                    "إحدى العملتين غير متوفرة في بيانات الأسعار.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void LoadCurrencies()
        {
            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            foreach (string code in latestData.Rates.Keys)
            {
                cmbFrom.Items.Add(code);
                cmbTo.Items.Add(code);
            }

            if (cmbFrom.Items.Contains("USD"))
                cmbFrom.SelectedItem = "USD";
            else if (cmbFrom.Items.Count > 0)
                cmbFrom.SelectedIndex = 0;

            if (cmbTo.Items.Contains("ILS"))
                cmbTo.SelectedItem = "ILS";
            else if (cmbTo.Items.Count > 1)
                cmbTo.SelectedIndex = 1;
            else if (cmbTo.Items.Count > 0)
                cmbTo.SelectedIndex = 0;

            DateTime date = DateTime.ParseExact(
                latestData.Date,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture
            );

            lblLatest.RightToLeft = RightToLeft.Yes;
            lblLatest.TextAlign = ContentAlignment.MiddleLeft;

            lblLatest.Text =
                "أحدث تاريخ للأسعار: \u200E" +
                date.ToString(
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture
                );
        }

        private bool Calculate(bool showErrors)
        {
            if (cmbFrom.SelectedItem == null ||
                cmbTo.SelectedItem == null)
                return false;

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            decimal sourceRate;
            decimal targetRate;

            if (!latestData.Rates.TryGetValue(from, out sourceRate) ||
                !latestData.Rates.TryGetValue(to, out targetRate) ||
                sourceRate <= 0)
            {
                txtResult.Text = "";
                lblRate.Text = "";
                return false;
            }

            decimal unit = targetRate / sourceRate;

            lblRate.Text =
                "1 " + from + " = " +
                unit.ToString(
                    "0.000000",
                    CultureInfo.InvariantCulture
                ) +
                " " + to;

            decimal amount;

            if (!decimal.TryParse(
                txtAmount.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out amount) || amount < 0)
            {
                txtResult.Text = "";

                if (showErrors)
                {
                    MessageBox.Show(
                        "أدخل مبلغاً رقمياً غير سالب.",
                        "خطأ في الإدخال",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }

                return false;
            }

            decimal result = amount * unit;

            txtResult.Text =
                result.ToString(
                    "0.0000",
                    CultureInfo.InvariantCulture
                ) +
                " " + to;

            return true;
        }

        private void SwapClick(object sender, EventArgs e)
        {
            int oldFrom = cmbFrom.SelectedIndex;
            int oldTo = cmbTo.SelectedIndex;

            if (oldFrom < 0 || oldTo < 0)
                return;

            cmbFrom.SelectedIndex = oldTo;
            cmbTo.SelectedIndex = oldFrom;

            Calculate(false);
        }

        private void FavoriteClick(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null ||
                cmbTo.SelectedItem == null)
                return;

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            bool added = FavoritesStore.Add(from, to);

            MessageBox.Show(
                added
                    ? "تمت إضافة " + from + " → " + to + " للمفضلة."
                    : "هذا الزوج موجود مسبقاً في المفضلة.",
                "المفضلة",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private static void MakeRightAligned(ComboBox cmb)
        {
            cmb.DrawMode = DrawMode.OwnerDrawFixed;
            cmb.ItemHeight = 24;

            cmb.DrawItem += (s, e) =>
            {
                e.DrawBackground();

                if (e.Index >= 0)
                {
                    using (var sf = new StringFormat())
                    using (var br = new SolidBrush(e.ForeColor))
                    {
                        sf.Alignment = StringAlignment.Far;
                        sf.LineAlignment = StringAlignment.Center;

                        var rect = new RectangleF(
                            e.Bounds.X,
                            e.Bounds.Y,
                            e.Bounds.Width - 6,
                            e.Bounds.Height
                        );

                        e.Graphics.DrawString(
                            cmb.Items[e.Index].ToString(),
                            e.Font,
                            br,
                            rect,
                            sf
                        );
                    }
                }

                e.DrawFocusRectangle();
            };
        }

        private void BuildUI()
        {
            Text = "Currency Converter Application";
            Size = new Size(1000, 620);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);
            BackColor = Color.White;

            Color blue = ColorTranslator.FromHtml("#2E6DA4");

            Func<string, Button> makeButton = t =>
            {
                var b = new Button
                {
                    Text = t,
                    Dock = DockStyle.Fill,
                    Margin = new Padding(3, 6, 3, 0),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = blue,
                    ForeColor = Color.White
                };

                b.FlatAppearance.BorderSize = 0;
                return b;
            };

            Func<string, Label> makeLabel = t => new Label
            {
                Text = t,
                Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.Yes,
                TextAlign = ContentAlignment.MiddleLeft
            };

        
            Func<string, Label> makeFieldLabel = t => new Label
            {
                Text = t,
                Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.No,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(4, 0, 0, 0)
            };

            cmbFrom = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };

            cmbTo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };

            MakeRightAligned(cmbFrom);
            MakeRightAligned(cmbTo);

            txtAmount = new TextBox
            {
                Text = "100",
                TextAlign = HorizontalAlignment.Right,
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };

            txtResult = new TextBox
            {
                ReadOnly = true,
                BackColor = Color.White,
                TextAlign = HorizontalAlignment.Right,
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };

            var btnSwap = makeButton("⇅ تبديل العملات");
            var btnConvert = makeButton("تحويل");
            var btnFav = makeButton("★ إضافة للمفضلة");

            btnSwap.RightToLeft = RightToLeft.Yes;
            btnConvert.RightToLeft = RightToLeft.Yes;
            btnFav.RightToLeft = RightToLeft.Yes;
            btnSwap.Margin = new Padding(3, 6, 3, 6);

           
            btnFav.Margin = new Padding(3, 6, 25, 0);

            lblRate = new Label
            {
                Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.No,
                TextAlign = ContentAlignment.TopCenter,
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                ForeColor = Color.Black,
                BackColor = Color.White,
                Padding = new Padding(0, 2, 0, 0)
            };

          
            var table = new TableLayoutPanel
            {
                Width = 440,
                Height = 410,
                ColumnCount = 2,
                RowCount = 9,
                RightToLeft = RightToLeft.No
            };

            table.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 300));

            table.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 140));

            int[] heights = { 50, 30, 46, 46, 46, 46, 46, 48, 30 };

            foreach (int h in heights)
                table.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, h));

            var title = makeLabel("تحويل العملات");
            title.Font = new Font("Segoe UI", 16, FontStyle.Bold);

            table.Controls.Add(title, 0, 0);
            table.SetColumnSpan(title, 2);

            lblLatest = makeLabel("");

            table.Controls.Add(lblLatest, 0, 1);
            table.SetColumnSpan(lblLatest, 2);

            table.Controls.Add(cmbFrom, 0, 2);
            table.Controls.Add(makeFieldLabel("من عملة"), 1, 2);

            table.Controls.Add(txtAmount, 0, 3);
            table.Controls.Add(makeFieldLabel("المبلغ"), 1, 3);

            table.Controls.Add(btnSwap, 0, 4);

            table.Controls.Add(cmbTo, 0, 5);
            table.Controls.Add(makeFieldLabel("إلى عملة"), 1, 5);

            table.Controls.Add(txtResult, 0, 6);
            table.Controls.Add(makeFieldLabel("المبلغ بعد التحويل"), 1, 6);

           
            var buttons = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0)
            };

            buttons.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 45));

            buttons.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 55));

            buttons.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            buttons.Controls.Add(btnConvert, 0, 0);
            buttons.Controls.Add(btnFav, 1, 0);

            table.Controls.Add(buttons, 0, 7);
            table.SetColumnSpan(buttons, 2);

            table.Controls.Add(lblRate, 0, 8);
            table.SetColumnSpan(lblRate, 2);

            cmbFrom.SelectedIndexChanged +=
                (s, e) => Calculate(false);

            cmbTo.SelectedIndexChanged +=
                (s, e) => Calculate(false);

            txtAmount.TextChanged +=
                (s, e) => Calculate(false);

            btnSwap.Click += SwapClick;
            btnConvert.Click += (s, e) => Calculate(true);
            btnFav.Click += FavoriteClick;

            var content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            content.Controls.Add(table);

            Action place = () =>
            {
                table.Location = new Point(
                    Math.Max(10, content.Width - table.Width - 40),
                    25
                );
            };

            content.Resize += (s, e) => place();

            Controls.Add(content);

            Shown += (s, e) => place();
        }
    }
}