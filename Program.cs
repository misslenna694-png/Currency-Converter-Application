using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using Currency_Converter_Application.Forms;

namespace Currency_Converter_Application
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
           
            CultureInfo culture = new CultureInfo("en-GB");

            culture.DateTimeFormat.Calendar = new GregorianCalendar();

            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new LoginForm());
        }
    }
}