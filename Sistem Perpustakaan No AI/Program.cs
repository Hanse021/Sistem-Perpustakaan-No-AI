using Sistem_Perpustakaan_No_AI;
using System;
using System.Windows.Forms;

namespace SistemPerpustakaan
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new FrmDashboard());
        }
    }
}