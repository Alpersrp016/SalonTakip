 using SalonTakip.BLL;
using SalonTakip.Entities;

namespace SalonTakip.UI;

public class UyeForm : Form
{
    private readonly UygulamaServisleri _servisler;
    private List<Uye> _uyeler = new();

    private readonly DataGridView _tablo = new();
    private readonly TextBox _txtAd = new();
    private readonly TextBox _txtSoyad = new();
    private readonly TextBox _txtTelefon = new();
    private readonly ComboBox _cmbPaket = new();
    private readonly ComboBox _cmbTaksit = new();
    private readonly CheckBox _chkSadeceAktif = new();
    private readonly TextBox _txtAra = new();

    // Paket seçim kutusunda "Ad - Fiyat" yazması için küçük bir sarmalayıcı.
    private class PaketSecenegi
    {
        public Paket Paket { get; }

        public PaketSecenegi(Paket paket)
        {
            Paket = paket;
        }

        public override string ToString()
        {
            return $"{Paket.Ad} - {Paket.Fiyat:N2} TL";
        }
    }

    public UyeForm(UygulamaServisleri servisler)
    {
        _servisler = servisler;

        Text = "Üyeler";
        Size = new Size(1050, 560);
        StartPosition = FormStartPosition.CenterParent;

        ArayuzuKur();
        PaketleriYukle();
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
        _tablo.SelectionChanged += (s, e) => SeciliUyeyiKutularaDoldur();

        var ust = new Panel { Dock = DockStyle.Top, Height = 150 };

        ust.Controls.Add(Etiket("Ad", 15, 10));
        ust.Controls.Add(Etiket("Soyad", 200, 10));
        ust.Controls.Add(Etiket("Telefon", 385, 10));
        ust.Controls.Add(Etiket("Paket", 570, 10));
        ust.Controls.Add(Etiket("Taksit", 825, 10));

        Kutu(_txtAd, 15, 32, 170);
        Kutu(_txtSoyad, 200, 32, 170);
        Kutu(_txtTelefon, 385, 32, 170);
        ust.Controls.Add(_txtAd);
        ust.Controls.Add(_txtSoyad);
        ust.Controls.Add(_txtTelefon);

        _cmbPaket.Location = new Point(570, 32);
        _cmbPaket.Width = 240;
        _cmbPaket.DropDownStyle = ComboBoxStyle.DropDownList;
        ust.Controls.Add(_cmbPaket);

        _cmbTaksit.Location = new Point(825, 32);
        _cmbTaksit.Width = 70;
        _cmbTaksit.DropDownStyle = ComboBoxStyle.DropDownList;
        for (int i = 1; i <= 12; i++)
            _cmbTaksit.Items.Add(i);
        _cmbTaksit.SelectedIndex = 0;
        ust.Controls.Add(_cmbTaksit);

        ust.Controls.Add(Dugme("Ekle", 15, 75, 100, (s, e) => Ekle()));
        ust.Controls.Add(Dugme("Güncelle", 125, 75, 100, (s, e) => Guncelle()));
        ust.Controls.Add(Dugme("Pasife Al", 235, 75, 100, (s, e) => PasifeAl()));
        ust.Controls.Add(Dugme("Aktife Al", 345, 75, 100, (s, e) => AktifeAl()));
        ust.Controls.Add(Dugme("Temizle", 455, 75, 100, (s, e) => Temizle()));
        ust.Controls.Add(Dugme("Üyelik Sat", 565, 75, 120, (s, e) => UyelikSat()));

        _chkSadeceAktif.Text = "Sadece aktif üyeler";
        _chkSadeceAktif.Location = new Point(710, 79);
        _chkSadeceAktif.AutoSize = true;
        _chkSadeceAktif.CheckedChanged += (s, e) => Listele();
        ust.Controls.Add(_chkSadeceAktif);

        // Arama satırı: Enter'a ya da Ara düğmesine basınca çalışır.
        ust.Controls.Add(Etiket("Üye ara", 15, 119));
        _txtAra.Location = new Point(85, 116);
        _txtAra.Width = 300;
        _txtAra.PlaceholderText = "Ad, soyad veya telefon";
        _txtAra.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Listele();
            }
        };
        ust.Controls.Add(_txtAra);
        ust.Controls.Add(Dugme("Ara", 395, 114, 80, (s, e) => Listele()));
        ust.Controls.Add(Dugme("Aramayı Temizle", 485, 114, 130, (s, e) =>
        {
            _txtAra.Clear();
            Listele();
        }));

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

    private static Button Dugme(string metin, int x, int y, int genislik, EventHandler tiklama)
    {
        var dugme = new Button
        {
            Text = metin,
            Location = new Point(x, y),
            Size = new Size(genislik, 28)
        };
        dugme.Click += tiklama;
        return dugme;
    }

    // Satışa açık (aktif) paketler seçim kutusuna yüklenir.
    private void PaketleriYukle()
    {
        _cmbPaket.Items.Clear();
        _cmbPaket.Items.Add("(Paket seçilmedi)");

        foreach (Paket paket in _servisler.Paketler.Listele(true))
            _cmbPaket.Items.Add(new PaketSecenegi(paket));

        _cmbPaket.SelectedIndex = 0;
    }

    private int SeciliTaksit()
    {
        return _cmbTaksit.SelectedItem is int taksit ? taksit : 1;
    }

    private void Listele()
    {
           _uyeler = _servisler.Uyeler.Ara(_txtAra.Text, _chkSadeceAktif.Checked).ToList();

        // Paket, kalan süre ve borç hesabı BLL'den (Ozet) gelir, ekran yalnızca gösterir.
        _tablo.DataSource = _uyeler
            .Select(u =>
            {
                UyelikOzeti? ozet = _servisler.Satislar.Ozet(u, DateTime.Today);
                return new
                {
                    u.Ad,
                    u.Soyad,
                    u.Telefon,
                    Durum = u.Aktif ? "Aktif" : "Pasif",
                    Paket = ozet?.PaketAdi ?? "-",
                    Kalan = KalanMetni(ozet),
                    Borç = ozet == null ? "-" : ozet.KalanBorc.ToString("N2") + " TL"
                };
            })
            .ToList();
    }

    private static string KalanMetni(UyelikOzeti? ozet)
    {
        if (ozet == null)
            return "-";
        if (!ozet.Aktif)
            return "Bitti";
        if (ozet.KalanSeans.HasValue)
            return ozet.KalanSeans + " seans";
        if (ozet.KalanGun.HasValue)
            return ozet.KalanGun + " gün";
        return "-";
    }

    private Uye? SeciliUye()
    {
        if (_tablo.CurrentRow == null)
            return null;

        int sira = _tablo.CurrentRow.Index;
        if (sira < 0 || sira >= _uyeler.Count)
            return null;

        return _uyeler[sira];
    }

    private void SeciliUyeyiKutularaDoldur()
    {
        var uye = SeciliUye();
        if (uye == null)
            return;

        _txtAd.Text = uye.Ad;
        _txtSoyad.Text = uye.Soyad;
        _txtTelefon.Text = uye.Telefon;
    }

    // Paket seçilmişse üyeyi kaydeder ve üyeliği de satar, seçilmemişse yalnızca üyeyi kaydeder.
    private void Ekle()
    {
        try
        {
            Uye uye = _servisler.Uyeler.Ekle(_txtAd.Text, _txtSoyad.Text, _txtTelefon.Text);
            _txtAra.Clear();

            if (_cmbPaket.SelectedItem is PaketSecenegi secenek)
                _servisler.Satislar.Sat(uye, secenek.Paket, SeciliTaksit(), DateTime.Today);

            Listele();
            Temizle();
        }
        catch (Exception ex)
        {
            Hata(FormYardimcisi.HataMesaji(ex));
            Listele();
        }
    }

    private void UyelikSat()
    {
        var uye = SeciliUye();
        if (uye == null)
        {
            Hata("Önce listeden bir üye seçin.");
            return;
        }

        if (_cmbPaket.SelectedItem is not PaketSecenegi secenek)
        {
            Hata("Önce bir paket seçin.");
            return;
        }

        try
        {
            _servisler.Satislar.Sat(uye, secenek.Paket, SeciliTaksit(), DateTime.Today);
            UyelikOzeti? ozet = _servisler.Satislar.Ozet(uye, DateTime.Today);
            Listele();

            Bilgi($"Üyelik satıldı: {secenek.Paket.Ad}\n" +
                  $"Ödenecek toplam: {ozet?.KalanBorc:N2} TL ({SeciliTaksit()} taksit)");
        }
        catch (Exception ex)
        {
            Hata(FormYardimcisi.HataMesaji(ex));
        }
    }

    private void Guncelle()
    {
        var uye = SeciliUye();
        if (uye == null)
        {
            Hata("Önce listeden bir üye seçin.");
            return;
        }

        try
        {
            _servisler.Uyeler.Guncelle(uye, _txtAd.Text, _txtSoyad.Text, _txtTelefon.Text);
            Listele();
        }
        catch (Exception ex)
        {
            Hata(FormYardimcisi.HataMesaji(ex));
        }
    }

    private void PasifeAl()
    {
        var uye = SeciliUye();
        if (uye == null)
        {
            Hata("Önce listeden bir üye seçin.");
            return;
        }

        var cevap = MessageBox.Show(
            $"{uye.AdSoyad} pasife alınsın mı?", "Onay",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes)
            return;

        try
        {
            _servisler.Uyeler.PasifeAl(uye);
            Listele();
        }
        catch (Exception ex)
        {
            Hata(FormYardimcisi.HataMesaji(ex));
        }
    }
        private void AktifeAl()
    {
        var uye = SeciliUye();
        if (uye == null)
        {
            Hata("Önce listeden bir üye seçin.");
            return;
        }

        try
        {
            _servisler.Uyeler.AktifeAl(uye);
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
        _txtSoyad.Clear();
        _txtTelefon.Clear();
        _cmbPaket.SelectedIndex = 0;
        _cmbTaksit.SelectedIndex = 0;
        _tablo.ClearSelection();
        _tablo.CurrentCell = null;
    }

    private static void Hata(string mesaj)
    {
        MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private static void Bilgi(string mesaj)
    {
        MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}