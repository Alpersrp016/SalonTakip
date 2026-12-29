 using SalonTakip.BLL;

namespace SalonTakip.UI;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Servisler uygulama açılırken bir kez kurulur, formlara parametre olarak verilir.
        // Veriler MySQL'de tutulur; bağlantı kurulamazsa uygulama anlaşılır bir mesajla kapanır.
        UygulamaServisleri servisler;
        try
        {
            servisler = UygulamaServisleri.MySqlIle();
        }
        catch (Exception)
        {
            MessageBox.Show(
                "Veritabanına bağlanılamadı.\n\nİnternet ya da VPN bağlantınızı ve ayar dosyasını (appsettings.local.json) kontrol edip uygulamayı yeniden açın.",
                "SalonTakip", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new AnaForm(servisler));
    }
}