using System;
using System.Drawing;
using System.Windows.Forms;
using Currency_Converter_Application.Forms;

namespace Currency_Converter_Application
{
    public partial class LoginForm : Form
    {
        private bool isLoginSuccessful = false;

        public LoginForm()
        {
            InitializeComponent();
            BuildLayout();
            this.FormClosed += LoginForm_FormClosed;
        }

     
        private void BuildLayout()
        {
            Text = "Currency Converter Application";
            RightToLeft = RightToLeft.Yes;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(640, 400);
            MinimumSize = new Size(560, 380);
            BackColor = Color.FromArgb(245, 248, 252);
            Font = new Font("Segoe UI", 11F);

            
            Controls.Clear();

          
            txtUsername.Clear();
            txtPassword.Clear();
            txtPassword.UseSystemPasswordChar = true;

            foreach (TextBox t in new[] { txtUsername, txtPassword })
            {
                t.Dock = DockStyle.None;
                t.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                t.RightToLeft = RightToLeft.No;
                t.TextAlign = HorizontalAlignment.Right;
                t.BorderStyle = BorderStyle.FixedSingle;
                t.Font = new Font("Segoe UI", 11F);
                t.Margin = new Padding(6, 0, 6, 0);
            }

 
            btnlogin.Text = "تسجيل الدخول";
            btnlogin.Dock = DockStyle.None;
            btnlogin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnlogin.AutoSize = false;
            btnlogin.Height = 32;
            btnlogin.MinimumSize = new Size(0, 0);
            btnlogin.MaximumSize = new Size(0, 0);
            btnlogin.Margin = new Padding(6, 0, 6, 0);   
            btnlogin.Font = new Font("Segoe UI", 10F);
            btnlogin.FlatStyle = FlatStyle.Flat;
            btnlogin.FlatAppearance.BorderSize = 0;
            btnlogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(31, 58, 95);
            btnlogin.BackColor = Color.FromArgb(37, 104, 163);
            btnlogin.ForeColor = Color.White;
            btnlogin.TextAlign = ContentAlignment.MiddleCenter;
            btnlogin.RightToLeft = RightToLeft.Yes;
            btnlogin.UseVisualStyleBackColor = false;
            btnlogin.Cursor = Cursors.Hand;
            AcceptButton = btnlogin;   

            // العنوان
            var title = new Label
            {
                Text = "نظام تحويل العملات",
                Font = new Font("Segoe UI", 18F),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

          
            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                Padding = new Padding(25, 8, 25, 8),
                RightToLeft = RightToLeft.Yes,
                BackColor = Color.White
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));   
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

            table.Controls.Add(title, 0, 0);
            table.SetColumnSpan(title, 2);

            table.Controls.Add(MakeLabel("اسم المستخدم"), 0, 1);
            table.Controls.Add(txtUsername, 1, 1);

            table.Controls.Add(MakeLabel("كلمة المرور"), 0, 2);
            table.Controls.Add(txtPassword, 1, 2);

            table.Controls.Add(btnlogin, 0, 3);
            table.SetColumnSpan(btnlogin, 2);


            var card = new Panel
            {
                Size = new Size(440, 250),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            card.Controls.Add(table);
            Controls.Add(card);

            Action center = () =>
            {
                card.Location = new Point(
                    Math.Max(0, (ClientSize.Width - card.Width) / 2),
                    Math.Max(0, (ClientSize.Height - card.Height) / 2));
            };
            Resize += (s, e) => center();
            Shown += (s, e) => center();
            center();

            txtUsername.Focus();
        }

        private static Label MakeLabel(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft   
            };
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "Admin" && password == "123")
            {
                isLoginSuccessful = true;

                MainForm mainForm = new MainForm();

               
                mainForm.FormClosed += (s, args) => Application.Exit();

                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(
                    "اسم المستخدم أو كلمة المرور غير صحيحة.",
                    "فشل تسجيل الدخول",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign
                );

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void LoginForm_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            if (!isLoginSuccessful)
            {
                Application.Exit();
            }
        }
    }
}