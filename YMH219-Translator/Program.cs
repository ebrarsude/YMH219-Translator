namespace YMH219_Translator
{
    internal static class Program
    {
        /// <summary>
        ///  Uygulamanın ana giriş noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Yüksek DPI ve varsayılan yazı tipi gibi uygulama ayarları için
            // bkz. https://aka.ms/applicationconfiguration
            ApplicationConfiguration.Initialize();
            Application.Run(new AnaForm());
        }
    }
}
