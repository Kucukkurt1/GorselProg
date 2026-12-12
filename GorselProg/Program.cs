namespace GorselProg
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
            try
            {
                Data.Db.Hazirla();
                Data.OrnekDepo.Yukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "SQL Server Express üzerindeki KutuphaneDb açılamadı.\n\n" + ex.Message,
                    "Kütüphane",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            Application.Run(new Forms.FrmGiris());
        }
    }
}