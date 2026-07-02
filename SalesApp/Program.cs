using System;
using System.Windows.Forms;
using SalesApp.UI; // Thêm dòng này để gọi thư mục UI

namespace SalesApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}