using AkilliKlinik.Forms;

namespace AkilliKlinik;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        while (true)
        {
            using var loginForm = new FrmLogin();
            if (loginForm.ShowDialog() != DialogResult.OK)
            {
                break;
            }

            using var anaEkran = new FrmAnaEkran();
            Application.Run(anaEkran);

            if (!anaEkran.OturumKapatildi)
            {
                break;
            }
        }
    }
}