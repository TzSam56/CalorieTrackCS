using CalorieTrackCS.Views;
using System;
using System.Windows.Forms;
namespace CalorieTrackCS
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmLogin());
        }
    }
}
