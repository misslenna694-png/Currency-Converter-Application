using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Currency_Converter_Application.Services;

namespace Currency_Converter_Application.Forms
{
    public partial class MainForm : Form
    {
        private Panel root;
        private Panel sidebar;
        private Panel content;
        private Button btnToggleSidebar;

        private readonly List<Button> menuButtons =
            new List<Button>();

        private readonly Dictionary<Type, Form> pages =
            new Dictionary<Type, Form>();

        private CurrencyService currencyService;
        private ToolTip toolTip;

        private bool isSidebarCollapsed = false;

        private readonly int expandedWidth = 220;
        private readonly int collapsedWidth = 75;

        private readonly Color navy =
            Color.FromArgb(25, 42, 70);

        private readonly Color blue =
            Color.FromArgb(45, 105, 170);

        private readonly Color light =
            Color.FromArgb(240, 244, 248);

        public MainForm()
        {
            InitializeComponent();

            currencyService = new CurrencyService();
            toolTip = new ToolTip();

            BuildInterface();

            ShowPage<HomeForm>();
        }

        private void BuildInterface()
        {
            Text = "نظام تحويل العملات | Currency Converter Application";
            WindowState = FormWindowState.Normal;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1000, 620);
            MinimumSize = new Size(850, 560);
            BackColor = light;

            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            root = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = light,
                RightToLeft = RightToLeft.No
            };

            Controls.Add(root);

            content = new Panel
            {
                BackColor = light
            };

            sidebar = new Panel
            {
                BackColor = navy
            };

            root.Controls.Add(content);
            root.Controls.Add(sidebar);

            btnToggleSidebar = new Button
            {
                Text = "القائمة  ☰",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = navy,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                RightToLeft = RightToLeft.No
            };

            btnToggleSidebar.FlatAppearance.BorderSize = 0;
            btnToggleSidebar.Click += ToggleSidebar;

            sidebar.Controls.Add(btnToggleSidebar);

            AddMenuButton("⌂", "الرئيسية",
                () => ShowPage<HomeForm>());

            AddMenuButton("≡", "أسعار العملات",
                ShowRatesPage);

            AddMenuButton("⇄", "تحويل العملات",
                ShowConvertPage);

            AddMenuButton("★", "المفضلة",
                ShowFavoritesPage);

            AddMenuButton("↗️", "التحليل التاريخي",
                () => ShowPage<AnalysisForm>());

            AddMenuButton("↪", "تسجيل الخروج",
                Logout);

            root.Resize += (sender, e) => LayoutMain();

            LayoutMain();
        }

        private void LayoutMain()
        {
            if (sidebar == null || content == null)
                return;

            int sidebarWidth = isSidebarCollapsed
                ? collapsedWidth
                : expandedWidth;

            int width = root.ClientSize.Width;
            int height = root.ClientSize.Height;

            sidebar.SetBounds(
                width - sidebarWidth,
                0,
                sidebarWidth,
                height
            );

            content.SetBounds(
                0,
                0,
                width - sidebarWidth,
                height
            );

            btnToggleSidebar.SetBounds(
                0, 0, sidebarWidth, 50
            );

            for (int i = 0; i < menuButtons.Count; i++)
            {
                menuButtons[i].SetBounds(
                    0,
                    55 + (i * 60),
                    sidebarWidth,
                    60
                );
            }
        }

        private void AddMenuButton(
            string icon,
            string title,
            Action action)
        {
            Button btn = new Button
            {
                Text = icon + "  " + title,
                Tag = icon + "|" + title,
                FlatStyle = FlatStyle.Flat,
                BackColor = navy,
                ForeColor = Color.White,
                Font = new Font(
                    "Segoe UI", 11, FontStyle.Bold
                ),
                TextAlign = ContentAlignment.MiddleCenter,
                RightToLeft = RightToLeft.Yes,
                Cursor = Cursors.Hand
            };

            btn.FlatAppearance.BorderSize = 0;

            btn.Click += (sender, e) => action();

            btn.MouseEnter += (sender, e) =>
            {
                btn.BackColor = blue;
            };

            btn.MouseLeave += (sender, e) =>
            {
                btn.BackColor = navy;
            };

            sidebar.Controls.Add(btn);
            menuButtons.Add(btn);

            toolTip.SetToolTip(btn, title);
        }

        private void ToggleSidebar(object sender, EventArgs e)
        {
            isSidebarCollapsed = !isSidebarCollapsed;

            if (isSidebarCollapsed)
            {
                btnToggleSidebar.Text = "☰";

                foreach (Button btn in menuButtons)
                {
                    string[] parts = btn.Tag.ToString().Split('|');
                    btn.Text = parts[0];
                }
            }
            else
            {
                btnToggleSidebar.Text = "القائمة  ☰";

                foreach (Button btn in menuButtons)
                {
                    string[] parts = btn.Tag.ToString().Split('|');
                    btn.Text = parts[0] + "  " + parts[1];
                }
            }

            LayoutMain();
        }

        private void ShowPage<T>() where T : Form, new()
        {
            Type pageType = typeof(T);

            if (!pages.ContainsKey(pageType))
            {
                Form page = new T();

                PreparePage(page);

                pages.Add(pageType, page);
            }

            DisplayPage(pages[pageType]);
        }

        private void ShowRatesPage()
        {
            Type pageType = typeof(RatesForm);

            if (!pages.ContainsKey(pageType))
            {
                RatesForm page = new RatesForm(currencyService);

                PreparePage(page);

                pages.Add(pageType, page);
            }

            DisplayPage(pages[pageType]);
        }

        private void ShowConvertPage()
        {
            ShowConvertPage(null, null);
        }

        private void ShowConvertPage(string from, string to)
        {
            Type pageType = typeof(ConvertForm);

            if (!pages.ContainsKey(pageType))
            {
                ConvertForm page = new ConvertForm(currencyService);

                PreparePage(page);

                pages.Add(pageType, page);
            }

            ConvertForm convertPage =
                (ConvertForm)pages[pageType];

            if (!string.IsNullOrEmpty(from) &&
                !string.IsNullOrEmpty(to))
            {
                convertPage.SetCurrencyPair(from, to);
            }

            DisplayPage(convertPage);
        }

        private void ShowFavoritesPage()
        {
            Type pageType = typeof(FavoritesForm);

            if (!pages.ContainsKey(pageType))
            {
                FavoritesForm page = new FavoritesForm();

                page.PairSelected += (from, to) =>
                {
                    ShowConvertPage(from, to);
                };

                PreparePage(page);

                pages.Add(pageType, page);
            }

            FavoritesForm favoritesPage =
                (FavoritesForm)pages[pageType];

            favoritesPage.RefreshFavorites();

            DisplayPage(favoritesPage);
        }

        private void PreparePage(Form page)
        {
            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;
        }

        private void DisplayPage(Form page)
        {
            content.Controls.Clear();

            if (page.Parent != null)
                page.Parent.Controls.Remove(page);

            PreparePage(page);

            content.Controls.Add(page);

            page.Show();
            page.BringToFront();
        }

        private void Logout()
        {
            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من تسجيل الخروج؟",
                "تسجيل الخروج",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Restart();
            }
        }
    }
}