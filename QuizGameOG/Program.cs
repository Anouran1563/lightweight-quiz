using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lightweight_quiz
{
    internal static class Program
    {
        /// <summary>
        /// Der Haupteinstiegspunkt für die Anwendung.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            bool showStart = true;

            while (true)
            {
                DialogResult result;

                if (showStart)
                {
                    using (var intro = new FormStart())
                    {
                        result = intro.ShowDialog();
                    }
                }
                else
                {
                    using (var main = new Form1())
                    {
                        result = main.ShowDialog();
                    }
                }

                if (result == DialogResult.OK)
                {
                    showStart = !showStart;
                }
                else
                {
                    break; 
                }
            }
        }
    }
}
