 using SalonTakip.BLL;

namespace SalonTakip.UI;

public class AnaForm : Form
{
    private readonly UygulamaServisleri _servisler;

    public AnaForm(UygulamaServisleri servisler)
    {
        _servisler = servisler;

        Text = "SalonTakip - Spor Salonu Üyelik ve Ödeme Takip Sistemi";
        Size = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;

        var menu = new MenuStrip();

        var uyelerMenusu = new ToolStripMenuItem("Üyeler");
        uyelerMenusu.Click += (s, e) => UyeleriAc();

        var paketlerMenusu = new ToolStripMenuItem("Paketler");
        paketlerMenusu.Click += (s, e) => PaketleriAc();

        var cikisMenusu = new ToolStripMenuItem("Çıkış");
        cikisMenusu.Click += (s, e) => Close();

        menu.Items.Add(uyelerMenusu);
        menu.Items.Add(paketlerMenusu);
        menu.Items.Add(cikisMenusu);

        var karsilama = new Label
        {
            Text = "SalonTakip\nÜst menüden bir işlem seçin.",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 16)
        };

        // Fill olan kontrol önce eklenir, menü sonra (yoksa menünün altında kalır).
        Controls.Add(karsilama);
        Controls.Add(menu);
        MainMenuStrip = menu;
    }

    private void UyeleriAc()
    {
        using var form = new UyeForm(_servisler.Uyeler);
        form.ShowDialog(this);
    }

    private void PaketleriAc()
    {
        using var form = new PaketForm(_servisler.Paketler);
        form.ShowDialog(this);
    }
}