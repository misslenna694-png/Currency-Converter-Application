
namespace Currency_Converter_Application
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelLogin;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnlogin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelLogin = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnlogin = new System.Windows.Forms.Button();

            this.panelLogin.SuspendLayout();
            this.SuspendLayout();

            // Login Panel
            this.panelLogin.BackColor = System.Drawing.Color.White;
            this.panelLogin.Size = new System.Drawing.Size(500, 225);
            this.panelLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // Title
            this.labelTitle.Text = "نظام تحويل العملات";
            this.labelTitle.Font = new System.Drawing.Font(
                "Arial", 19, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(65, 80, 95);
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelTitle.Location = new System.Drawing.Point(20, 10);
            this.labelTitle.Size = new System.Drawing.Size(460, 45);

            // Username Label
            this.label1.Text = "اسم المستخدم";
            this.label1.Font = new System.Drawing.Font("Arial", 10);
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label1.Location = new System.Drawing.Point(355, 65);
            this.label1.Size = new System.Drawing.Size(110, 30);

            // Password Label
            this.label2.Text = "كلمة المرور";
            this.label2.Font = new System.Drawing.Font("Arial", 10);
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label2.Location = new System.Drawing.Point(355, 105);
            this.label2.Size = new System.Drawing.Size(110, 30);

            // Username
            this.txtUsername.Location = new System.Drawing.Point(25, 67);
            this.txtUsername.Size = new System.Drawing.Size(315, 27);
            this.txtUsername.Font = new System.Drawing.Font("Arial", 10);
            this.txtUsername.Text = "Admin";
            this.txtUsername.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;

            // Password
            this.txtPassword.Location = new System.Drawing.Point(25, 107);
            this.txtPassword.Size = new System.Drawing.Size(315, 27);
            this.txtPassword.Font = new System.Drawing.Font("Arial", 10);
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;

            // Login Button
            this.btnlogin.Location = new System.Drawing.Point(25, 160);
            this.btnlogin.Size = new System.Drawing.Size(440, 35);
            this.btnlogin.Text = "تسجيل الدخول";
            this.btnlogin.Font = new System.Drawing.Font(
                "Arial", 10, System.Drawing.FontStyle.Bold);
            this.btnlogin.BackColor = System.Drawing.Color.FromArgb(35, 105, 155);
            this.btnlogin.ForeColor = System.Drawing.Color.White;
            this.btnlogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnlogin.FlatAppearance.BorderSize = 0;
            this.btnlogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnlogin.Click +=
                new System.EventHandler(this.btnlogin_Click);

            // Add Controls
            this.panelLogin.Controls.Add(this.labelTitle);
            this.panelLogin.Controls.Add(this.label1);
            this.panelLogin.Controls.Add(this.label2);
            this.panelLogin.Controls.Add(this.txtUsername);
            this.panelLogin.Controls.Add(this.txtPassword);
            this.panelLogin.Controls.Add(this.btnlogin);

            this.panelLogin.ResumeLayout(false);
            this.panelLogin.PerformLayout();

            // LoginForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelLogin);
            this.Name = "LoginForm";
            this.Text = "Currency Converter Application";
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = System.Drawing.Color.FromArgb(242, 246, 249);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;

            // Center the white panel
            this.Load += (s, e) =>
            {
                this.panelLogin.Left =
                    (this.ClientSize.Width - this.panelLogin.Width) / 2;

                this.panelLogin.Top =
                    (this.ClientSize.Height - this.panelLogin.Height) / 2;
            };

            this.ResumeLayout(false);
        }
    }
}
