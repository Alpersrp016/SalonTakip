using SalonTakip.BLL;

namespace SalonTakip.UI;

public class AnaForm : Form
{
    private static readonly Color MenuRengi = Color.FromArgb(24, 36, 64);
    private static readonly Color DugmeUzerindeRengi = Color.FromArgb(52, 86, 160);

    private readonly UygulamaServisleri _servisler;

    public AnaForm(UygulamaServisleri servisler)
    {
        _servisler = servisler;

        Text = "SalonTakip - Spor Salonu Üyelik ve Ödeme Takip Sistemi";
        Size = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;

        var karsilama = new Label
        {
            Text = "SalonTakip\nSpor Salonu Üyelik ve Ödeme Takip Sistemi\n\nSol taraftan bir işlem seçin.",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 16)
        };

        var menuPaneli = new Panel
        {
            Dock = DockStyle.Left,
            Width = 200,
            BackColor = MenuRengi
        };

        var baslik = new Label
        {
            Text = "SalonTakip",
            Dock = DockStyle.Top,
            Height = 80,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 16, FontStyle.Bold)
        };

        var cikis = MenuDugmesiOlustur("Çıkış", 0, Close);
        cikis.Dock = DockStyle.Bottom;

        menuPaneli.Controls.Add(MenuDugmesiOlustur("Üyeler", 90, UyeleriAc));
        menuPaneli.Controls.Add(MenuDugmesiOlustur("Paketler", 150, PaketleriAc));
        menuPaneli.Controls.Add(MenuDugmesiOlustur("Ödemeler", 210, OdemeleriAc));
        menuPaneli.Controls.Add(MenuDugmesiOlustur("Giriş", 270, GirisleriAc));
        menuPaneli.Controls.Add(cikis);
        menuPaneli.Controls.Add(baslik);

        // Fill olan kontrol önce eklenir, sol panel sonra (yoksa panelin altında kalır).
        Controls.Add(karsilama);
        Controls.Add(menuPaneli);
    }

    private static Button MenuDugmesiOlustur(string metin, int y, Action tiklaninca)
    {
        var dugme = new Button
        {
            Text = metin,
            Location = new Point(0, y),
            Size = new Size(200, 56),
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            BackColor = MenuRengi,
            Font = new Font("Segoe UI", 12),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(20, 0, 0, 0),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        dugme.FlatAppearance.BorderSize = 0;
        dugme.FlatAppearance.MouseOverBackColor = DugmeUzerindeRengi;
        dugme.Click += (s, e) => tiklaninca();
        return dugme;
    }

    private void UyeleriAc()
    {
        using var form = new UyeForm(_servisler);
        form.ShowDialog(this);
    }

    private void PaketleriAc()
    {
        using var form = new PaketForm(_servisler.Paketler);
        form.ShowDialog(this);
    }

    private void OdemeleriAc()
    {
        using var form = new OdemeForm(_servisler);
        form.ShowDialog(this);
    }

    private void GirisleriAc()
    {
        using var form = new GirisForm(_servisler);
        form.ShowDialog(this);
    }
}
