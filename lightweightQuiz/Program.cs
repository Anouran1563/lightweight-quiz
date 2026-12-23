namespace lightweightQuiz
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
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