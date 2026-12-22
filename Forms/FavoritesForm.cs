using System;
using System.Drawing;
using System.Windows.Forms;

namespace Currency_Converter_Application.Forms
{
    public partial class FavoritesForm : Form
    {
        private const int HeaderH = 42;
        private const int RowH = 42;
        private const int MaxRows = 8;

        private Label lblTitle;
        private Label lblInstruction;
        private DataGridView dgvFavorites;
        private Button btnUse;
        private Button btnDelete;

        public event Action<string, string> PairSelected;

        private readonly Color navy = Color.FromArgb(25, 63, 99);
        private readonly Color blue = Color.FromArgb(35, 112, 164);
        private readonly Color light = Color.FromArgb(242, 247, 250);

        public FavoritesForm()
        {
            BuildInterface();
            RefreshFavorites();
        }

        public void RefreshFavorites()
        {
            dgvFavorites.Rows.Clear();

            foreach (Tuple<string, string> pair in FavoritesStore.Pairs)
            {
                dgvFavorites.Rows.Add(pair.Item1, pair.Item2);
            }

            dgvFavorites.ClearSelection();

         
            ArrangeControls();
        }

        private void BuildInterface()
        {
            Text = "Currency Converter Application";
            BackColor = light;
            Font = new Font("Arial", 10);
            RightToLeft = RightToLeft.Yes;
            Dock = DockStyle.Fill;

            lblTitle = new Label
            {
                Text = "التحويلات المفضلة",
                Font = new Font("Arial", 19, FontStyle.Bold),
                ForeColor = navy,
                AutoSize = true
            };

            btnUse = CreateButton("استخدام الزوج");
            btnDelete = CreateButton("حذف المحدد");

            dgvFavorites = new DataGridView
            {
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AllowUserToResizeColumns = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                EnableHeadersVisualStyles = false,
                RightToLeft = RightToLeft.Yes,
                Font = new Font("Arial", 11),
                ScrollBars = ScrollBars.Vertical,
                Visible = false                
            };

            dgvFavorites.ColumnHeadersHeight = HeaderH;
            dgvFavorites.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvFavorites.RowTemplate.Height = RowH;

            dgvFavorites.ColumnHeadersDefaultCellStyle.BackColor = navy;
            dgvFavorites.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFavorites.ColumnHeadersDefaultCellStyle.SelectionBackColor = navy;
            dgvFavorites.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvFavorites.ColumnHeadersDefaultCellStyle.Font =
                new Font("Arial", 11, FontStyle.Bold);
            dgvFavorites.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvFavorites.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            dgvFavorites.DefaultCellStyle.Font = new Font("Arial", 11);
            dgvFavorites.DefaultCellStyle.BackColor = Color.White;
            dgvFavorites.DefaultCellStyle.ForeColor = navy;
            dgvFavorites.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(210, 228, 248);
            dgvFavorites.DefaultCellStyle.SelectionForeColor = navy;

            dgvFavorites.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(220, 235, 248);

            dgvFavorites.Columns.Add("From", "من عملة");
            dgvFavorites.Columns.Add("To", "إلى عملة");

          
            lblInstruction = new Label
            {
                Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج",
                Font = new Font("Arial", 11, FontStyle.Regular),
                ForeColor = Color.Black,
                AutoSize = true
            };

            btnUse.Click += BtnUse_Click;
            btnDelete.Click += BtnDelete_Click;
            dgvFavorites.CellDoubleClick += DgvFavorites_CellDoubleClick;

            Controls.Add(lblTitle);
            Controls.Add(btnUse);
            Controls.Add(btnDelete);
            Controls.Add(dgvFavorites);
            Controls.Add(lblInstruction);

            Resize += (s, e) => ArrangeControls();
            ArrangeControls();
        }

        private Button CreateButton(string text)
        {
            Button button = new Button
            {
                Text = text,
                BackColor = blue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = navy;

            return button;
        }

        private void ArrangeControls()
        {
            int width = Math.Min(700, ClientSize.Width - 50);

            if (width < 300)
                width = 300;

            int left = (ClientSize.Width - width) / 2;

            lblTitle.Location = new Point(
                left + width - lblTitle.PreferredWidth, 35);

            btnUse.SetBounds(
                left + width - 220, 90, 200, 38);

            btnDelete.SetBounds(
                left + width - 440, 90, 200, 38);

            int rows = FavoritesStore.Pairs.Count;
            int instructionTop = 140;

            if (rows == 0)
            {
            
                dgvFavorites.Visible = false;
            }
            else
            {
           
                int shown = Math.Min(rows, MaxRows);
                int height = HeaderH + shown * RowH + 2;

                dgvFavorites.SetBounds(left, 140, width, height);
                dgvFavorites.Visible = true;

                instructionTop = 140 + height + 12;
            }

            lblInstruction.Location = new Point(
                left + width - lblInstruction.PreferredWidth, instructionTop);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى اختيار الزوج المراد حذفه.");
                return;
            }

            int index = dgvFavorites.SelectedRows[0].Index;

            if (index >= 0 && index < FavoritesStore.Pairs.Count)
            {
                FavoritesStore.Pairs.RemoveAt(index);
                RefreshFavorites();
            }
        }

        private void BtnUse_Click(object sender, EventArgs e)
        {
            UseSelectedPair();
        }

        private void DgvFavorites_CellDoubleClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dgvFavorites.ClearSelection();
                dgvFavorites.Rows[e.RowIndex].Selected = true;
                UseSelectedPair();
            }
        }

        private void UseSelectedPair()
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى اختيار زوج العملات أولاً.");
                return;
            }

            int index = dgvFavorites.SelectedRows[0].Index;

            if (index >= 0 && index < FavoritesStore.Pairs.Count)
            {
                Tuple<string, string> pair =
                    FavoritesStore.Pairs[index];

                PairSelected?.Invoke(pair.Item1, pair.Item2);
            }
        }
    }
}