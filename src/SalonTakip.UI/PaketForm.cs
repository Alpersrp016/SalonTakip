using SalonTakip.BLL;
using SalonTakip.Entities;

namespace SalonTakip.UI;

public class PaketForm : Form
{
    private readonly PaketServisi _servis;
    private List<Paket> _paketler = new();

    private readonly DataGridView _tablo = new();
    private readonly TextBox _txtAd = new();
    private readonly TextBox _txtFiyat = new();
    private readonly ComboBox _cmbTur = new();
    private readonly Label _lblDeger = new();
    private readonly TextBox _txtDeger = new();
    private readonly CheckBox _chkSadeceAktif = new();

    public PaketForm(PaketServisi servis)
    {
        _servis = servis;

        Text = "Paketler";
        Size = new Size(900, 520);
        StartPosition = FormStartPosition.CenterParent;

        ArayuzuKur();
        Listele();
    }

    private void ArayuzuKur()
    {
        _tablo.Dock = DockStyle.Fill;
        _tablo.ReadOnly = true;
        _tablo.AllowUserToAddRows = false;
        _tablo.MultiSelect = false;
        _tablo.RowHeadersVisible = false;
        _tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _tablo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _tablo.SelectionChanged += (s, e) => SeciliPaketiKutularaDoldur();

        var ust = new Panel { Dock = DockStyle.Top, Height = 120 };

        ust.Controls.Add(Etiket("Ad", 15, 10));
        ust.Controls.Add(Etiket("Fiyat (TL)", 200, 10));
        ust.Controls.Add(Etiket("Tür", 385, 10));

        _lblDeger.Text = "Süre (gün)";
        _lblDeger.Location = new Point(570, 10);
        _lblDeger.AutoSize = true;
        ust.Controls.Add(_lblDeger);

        Kutu(_txtAd, 15, 32, 170);
        Kutu(_txtFiyat, 200, 32, 170);
        Kutu(_txtDeger, 570, 32, 140);

        _cmbTur.Location = new Point(385, 32);
        _cmbTur.Width = 170;
        _cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbTur.Items.Add("Süreli");
        _cmbTur.Items.Add("Seanslı");
        _cmbTur.SelectedIndex = 0;
        _cmbTur.SelectedIndexChanged += (s, e) => TurDegisti();

        ust.Controls.Add(_txtAd);
        ust.Controls.Add(_txtFiyat);
        ust.Controls.Add(_cmbTur);
        ust.Controls.Add(_txtDeger);

        ust.Controls.Add(Dugme("Ekle", 15, 75, (s, e) => Ekle()));
        ust.Controls.Add(Dugme("Güncelle", 125, 75, (s, e) => Guncelle()));
        ust.Controls.Add(Dugme("Pasife Al", 235, 75, (s, e) => PasifeAl()));
        ust.Controls.Add(Dugme("Aktife Al", 345, 75, (s, e) => AktifeAl()));
        ust.Controls.Add(Dugme("Temizle", 455, 75, (s, e) => Temizle()));

        _chkSadeceAktif.Text = "Sadece aktif paketler";
        _chkSadeceAktif.Location = new Point(590, 79);
        _chkSadeceAktif.AutoSize = true;
        _chkSadeceAktif.CheckedChanged += (s, e) => Listele();
        ust.Controls.Add(_chkSadeceAktif);

        // Fill olan tablo önce, üst panel sonra eklenir.
        Controls.Add(_tablo);
        Controls.Add(ust);
    }

    private static Label Etiket(string metin, int x, int y)
    {
        return new Label { Text = metin, Location = new Point(x, y), AutoSize = true };
    }

    private static void Kutu(TextBox kutu, int x, int y, int genislik)
    {
        kutu.Location = new Point(x, y);
        kutu.Width = genislik;
    }

    private static Button Dugme(string metin, int x, int y, EventHandler tiklama)
    {
        var dugme = new Button
        {
            Text = metin,
            Location = new Point(x, y),
            Size = new Size(100, 28)
        };
        dugme.Click += tiklama;
        return dugme;
    }

    private void TurDegisti()
    {
        _lblDeger.Text = _cmbTur.SelectedIndex == 0 ? "Süre (gün)" : "Seans sayısı";
    }

    private void Listele()
    {
        _paketler = _servis.Listele(_chkSadeceAktif.Checked).ToList();

        _tablo.DataSource = _paketler
            .Select(p => new
            {
                p.Ad,
                Tur = TurAdi(p),
                Fiyat = p.Fiyat.ToString("N2") + " TL",
                SureVeyaSeans = SureMetni(p),
                Durum = p.Aktif ? "Aktif" : "Pasif"
            })
            .ToList();
    }

    // Çok biçimlilik: paketin gerçek türüne göre farklı bilgi gösterilir.
    private static string TurAdi(Paket paket)
    {
        return paket switch
        {
            AylikPaket => "Süreli",
            SeansPaketi => "Seanslı",
            _ => "Bilinmiyor"
        };
    }

    private static string SureMetni(Paket paket)
    {
        return paket switch
        {
            AylikPaket aylik => aylik.SureGun + " gün",
            SeansPaketi seansli => seansli.SeansSayisi + " seans",
            _ => ""
        };
    }

    private Paket? SeciliPaket()
    {
        if (_tablo.CurrentRow == null)
            return null;

        int sira = _tablo.CurrentRow.Index;
        if (sira < 0 || sira >= _paketler.Count)
            return null;

        return _paketler[sira];
    }

    private void SeciliPaketiKutularaDoldur()
    {
        var paket = SeciliPaket();
        if (paket == null)
            return;

        _txtAd.Text = paket.Ad;
        _txtFiyat.Text = paket.Fiyat.ToString("0.##");

        switch (paket)
        {
            case AylikPaket aylik:
                _cmbTur.SelectedIndex = 0;
                _txtDeger.Text = aylik.SureGun.ToString();
                break;
            case SeansPaketi seansli:
                _cmbTur.SelectedIndex = 1;
                _txtDeger.Text = seansli.SeansSayisi.ToString();
                break;
        }
    }

    private void Ekle()
    {
        if (!decimal.TryParse(_txtFiyat.Text, out decimal fiyat))
        {
            Hata("Fiyat sayı olmalıdır.");
            return;
        }

        if (!int.TryParse(_txtDeger.Text, out int deger))
        {
            Hata(_lblDeger.Text + " tam sayı olmalıdır.");
            return;
        }

        try
        {
            if (_cmbTur.SelectedIndex == 0)
                _servis.AylikPaketEkle(_txtAd.Text, fiyat, deger);
            else
                _servis.SeansPaketiEkle(_txtAd.Text, fiyat, deger);

            Listele();
            Temizle();
        }
        catch (Exception ex)
        {
            Hata(FormYardimcisi.HataMesaji(ex));
        }
    }

    // Yalnızca ad ve fiyat güncellenir; süre ve seans sayısı satılmış üyelikleri bozmasın diye sabittir.
    private void Guncelle()
    {
        var paket = SeciliPaket();
        if (paket == null)
        {
            Hata("Önce listeden bir paket seçin.");
            return;
        }

        if (!decimal.TryParse(_txtFiyat.Text, out decimal fiyat))
        {
            Hata("Fiyat sayı olmalıdır.");
            return;
        }

        try
        {
            _servis.Guncelle(paket, _txtAd.Text, fiyat);
            Listele();
        }
        catch (Exception ex)
        {
            Hata(FormYardimcisi.HataMesaji(ex));
        }
    }

    private void PasifeAl()
    {
        var paket = SeciliPaket();
        if (paket == null)
        {
            Hata("Önce listeden bir paket seçin.");
            return;
        }

        var cevap = MessageBox.Show(
            $"{paket.Ad} paketi pasife alınsın mı?", "Onay",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes)
            return;

        try
        {
            _servis.PasifeAl(paket);
            Listele();
        }
        catch (Exception ex)
        {
            Hata(FormYardimcisi.HataMesaji(ex));
        }
    }
    private void AktifeAl()
    {
        var paket = SeciliPaket();
        if (paket == null)
        {
            Hata("Önce listeden bir paket seçin.");
            return;
        }

        try
        {
            _servis.AktifeAl(paket);
            Listele();
        }
        catch (Exception ex)
        {
            Hata(FormYardimcisi.HataMesaji(ex));
        }
    }
    private void Temizle()
    {
        _txtAd.Clear();
        _txtFiyat.Clear();
        _txtDeger.Clear();
        _cmbTur.SelectedIndex = 0;
        _tablo.ClearSelection();
        _tablo.CurrentCell = null;
    }

    private static void Hata(string mesaj)
    {
        MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}