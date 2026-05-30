namespace Notepad
{
    internal static class Program
    {
        /// <summary>
        ///  Notepad by ETS.
        /// </summary>
        [STAThread]
        static void Main()
        { 
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}