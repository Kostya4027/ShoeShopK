using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShoeStore
{
    static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения "ООО Обувь".
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Запускаем главную форму (которая сама управляет логином)
            Application.Run(new frmMain());
        }
    }
}
