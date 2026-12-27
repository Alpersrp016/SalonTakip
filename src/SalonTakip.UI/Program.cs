 using SalonTakip.BLL;

namespace SalonTakip.UI;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Servisler uygulama açılırken bir kez kurulur, formlara parametre olarak verilir.
        var servisler = new UygulamaServisleri();
        Application.Run(new AnaForm(servisler));
    }
}