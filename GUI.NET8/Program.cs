using Markbal;
using OfficeOpenXml;
using QuestPDF.Infrastructure;

namespace GUI.NET8
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //QuestPDF.Settings.License = LicenseType.Community;
            // To customize application configuration such as set high DPI settings or default font,
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new frm_Login());
        }
    }
}