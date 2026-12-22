using System;
using System.Drawing;
using System.Windows.Forms;

namespace Currency_Converter_Application.Forms
{
    public partial class HomeForm : Form
    {
        private Color navy = Color.FromArgb(25, 63, 99);
        private Color light = Color.FromArgb(242, 247, 250);

        public HomeForm()
        {
            InitializeComponent();
            BuildHomePage();
        }

        private void BuildHomePage()
        {
            Text = "الصفحة الرئيسية";
            BackColor = light;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false;
            Font = new Font("Arial", 11);

            Label title = new Label
            {
                Text = "مرحباً بك في نظام تحويل العملات",
                Dock = DockStyle.Top,
                Height = 100,
                Font = new Font("Arial", 22, FontStyle.Bold),
                ForeColor = navy,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Panel card = new Panel
            {
                Size = new Size(650, 300),
                BackColor = Color.White
            };

            Label description = new Label
            {
                Text =
                    "نظام متكامل لإدارة أسعار صرف العملات\n\n" +
                    "يمكنك من خلال النظام:\n\n" +
                    "• استعراض أسعار العملات حسب التاريخ.\n" +
                    "• تحويل المبالغ بين العملات المختلفة.\n" +
                    "• حفظ أزواج العملات المفضلة.\n" +
                    "• تحليل تغير أسعار الصرف تاريخياً.\n\n" +
                    "اختر إحدى الوظائف من القائمة الجانبية للبدء.",
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 13),
                ForeColor = Color.FromArgb(65, 75, 85),
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.Add(description);

            Controls.Add(card);
            Controls.Add(title);

            Action centerCard = () =>
            {
                card.Left = Math.Max(0,
                    (ClientSize.Width - card.Width) / 2);

                card.Top = 130;
            };

            centerCard();

            Resize += (sender, e) => centerCard();
        }
    }
}