using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Currency_Converter_Application.Services;
using Currency_Converter_Application.Models;

namespace Currency_Converter_Application.Forms
{
    public class RatesForm : Form
    {
        private readonly CurrencyService currencyService;

        private DataGridView grid;
        private ComboBox cmbDate;
        private Label lblCount;

        private readonly Dictionary<string, string> currencyNames =
            new Dictionary<string, string>
        {
            { "USD", "الدولار الأمريكي" },
            { "ILS", "الشيكل الإسرائيلي" },
            { "JOD", "الدينار الأردني" },
            { "EGP", "الجنيه المصري" },
            { "SAR", "الريال السعودي" },
            { "AED", "الدرهم الإماراتي" },
            { "KWD", "الدينار الكويتي" },
            { "QAR", "الريال القطري" },
            { "BHD", "الدينار البحريني" },
            { "OMR", "الريال العُماني" },
            { "TRY", "الليرة التركية" }
        };

        public RatesForm(CurrencyService service)
        {
            if (service == null)
                throw new ArgumentNullException("service");

            currencyService = service;

            BuildUI();
            LoadAvailableDates();
        }

        private void BuildUI()
        {
            Text = "Currency Converter Application";
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);
            RightToLeft = RightToLeft.No;

            Color navy = ColorTranslator.FromHtml("#1F3A5F");
            Color blue = ColorTranslator.FromHtml("#2E6DA4");

            grid = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 322,
                RightToLeft = RightToLeft.No,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                ScrollBars = ScrollBars.None,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.Single,
                GridColor = ColorTranslator.FromHtml("#D0D7E2"),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 34,
                ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                RowTemplate = { Height = 26 }
            };

            grid.ColumnHeadersDefaultCellStyle.BackColor = navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = navy;
            grid.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            grid.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            grid.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                ColorTranslator.FromHtml("#EEF2F7");

            grid.Columns.Add("rate", "لكل دولار");
            grid.Columns.Add("name", "العملة");
            grid.Columns.Add("code", "الرمز");

            lblCount = new Label
            {
                Dock = DockStyle.Top,
                Height = 35,
                RightToLeft = RightToLeft.Yes,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60
            };

            var lblDate = new Label
            {
                Text = "التاريخ:",
                Width = 70,
                Height = 28,
                RightToLeft = RightToLeft.Yes,
                TextAlign = ContentAlignment.MiddleLeft
            };

            cmbDate = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                RightToLeft = RightToLeft.No,
                Width = 200
            };

            cmbDate.SelectedIndexChanged += (s, e) =>
            {
                DisplaySelectedDate();
            };

            var btnImport = new Button
            {
                Text = "استيراد JSON",
                Width = 140,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = blue,
                ForeColor = Color.White,
                Location = new Point(0, 8)
            };

            btnImport.FlatAppearance.BorderSize = 0;
            btnImport.Click += ImportJsonFiles;

            topBar.Controls.AddRange(
                new Control[] { lblDate, cmbDate, btnImport });

            Action layoutTop = () =>
            {
                lblDate.Location =
                    new Point(topBar.Width - lblDate.Width - 10, 12);

                cmbDate.Location =
                    new Point(lblDate.Left - cmbDate.Width - 5, 10);
            };

            topBar.Resize += (s, e) => layoutTop();
            layoutTop();

            var lblTitle = new Label
            {
                Text = "أسعار العملات اليومية",
                Dock = DockStyle.Top,
                Height = 50,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                RightToLeft = RightToLeft.Yes,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var main = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(40, 20, 40, 20),
                BackColor = Color.White
            };

            main.Controls.Add(lblCount);
            main.Controls.Add(grid);
            main.Controls.Add(topBar);
            main.Controls.Add(lblTitle);

            Controls.Add(main);
        }

        private string EnglishDate(DateTime date)
        {
            return date.ToString(
                "dd-MM-yyyy",
                CultureInfo.InvariantCulture
            );
        }

        private void LoadAvailableDates()
        {
            cmbDate.Items.Clear();

            IList<string> dates = currencyService.GetAvailableDates();

            foreach (string date in dates)
            {
                DateTime parsedDate = DateTime.ParseExact(
                    date,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture
                );

                cmbDate.Items.Add(EnglishDate(parsedDate));
            }

            if (cmbDate.Items.Count > 0)
            {
                cmbDate.SelectedIndex = cmbDate.Items.Count - 1;
            }
            else
            {
                grid.Rows.Clear();
                lblCount.Text = "لا توجد بيانات أسعار متاحة.";
            }
        }

        private void DisplaySelectedDate()
        {
            if (cmbDate.SelectedItem == null)
                return;

            DateTime selectedDate = DateTime.ParseExact(
                cmbDate.SelectedItem.ToString(),
                "dd-MM-yyyy",
                CultureInfo.InvariantCulture
            );

            string dateKey = selectedDate.ToString(
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture
            );

            ExchangeData data = currencyService.GetDataByDate(dateKey);

            grid.Rows.Clear();

            if (data == null || data.Rates == null)
            {
                lblCount.Text = "لا توجد أسعار لهذا التاريخ.";
                return;
            }

            foreach (var item in data.Rates)
            {
                string code = item.Key;

                string name = currencyNames.ContainsKey(code)
                    ? currencyNames[code]
                    : code;

                grid.Rows.Add(
                    item.Value.ToString(
                        "0.0000",
                        CultureInfo.InvariantCulture
                    ),
                    name,
                    code
                );
            }

            lblCount.Text = "عدد العملات: " + data.Rates.Count;

            grid.ClearSelection();
        }

        private void ImportJsonFiles(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "اختيار ملفات أسعار العملات";
                dlg.Filter = "JSON files (*.json)|*.json";
                dlg.Multiselect = true;

                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                int importedCount = 0;
                StringBuilder errors = new StringBuilder();

                foreach (string file in dlg.FileNames)
                {
                    try
                    {
                        currencyService.ImportFile(file);
                        importedCount++;
                    }
                    catch (Exception ex)
                    {
                        errors.AppendLine(
                            Path.GetFileName(file) + ": " + ex.Message
                        );
                    }
                }

                LoadAvailableDates();

                string message =
                    "تم استيراد " + importedCount + " ملف بنجاح.";

                if (errors.Length > 0)
                {
                    message += Environment.NewLine +
                               Environment.NewLine +
                               "الملفات التي لم يتم استيرادها:" +
                               Environment.NewLine + errors;
                }

                MessageBox.Show(
                    message,
                    "نتيجة الاستيراد",
                    MessageBoxButtons.OK,
                    errors.Length > 0
                        ? MessageBoxIcon.Warning
                        : MessageBoxIcon.Information
                );
            }
        }
    }
}