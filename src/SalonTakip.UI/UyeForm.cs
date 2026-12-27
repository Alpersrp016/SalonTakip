using SalonTakip.BLL;
using SalonTakip.Entities;

namespace SalonTakip.UI;

public class UyeForm : Form
{
    private readonly UyeServisi _servis;
    private List<Uye> _uyeler = new();

    private readonly DataGridView _tablo = new();
    private readonly TextBox _txtAd = new();
    private readonly TextBox _txtSoyad = new();
    private readonly TextBox _txtTelefon = new();
    private readonly CheckBox _chkSadeceAktif = new();

    public UyeForm(UyeServisi servis)
    {
        _servis = servis;

        Text = "Üyeler";
        Size = new Size(780, 520);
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
        _tablo.SelectionChanged += (s, e) => SeciliUyeyiKutularaDoldur();

        var ust = new Panel { Dock = DockStyle.Top, Height = 110 };

        ust.Controls.Add(Etiket("Ad", 15, 10));
        ust.Controls.Add(Etiket("Soyad", 200, 10));
        ust.Controls.Add(Etiket("Telefon", 385, 10));

        Kutu(_txtAd, 15, 32);
        Kutu(_txtSoyad, 200, 32);
        Kutu(_txtTelefon, 385, 32);
        ust.Controls.Add(_txtAd);
        ust.Controls.Add(_txtSoyad);
        ust.Controls.Add(_txtTelefon);

        ust.Controls.Add(Dugme("Ekle", 15, 70, (s, e) => Ekle()));
        ust.Controls.Add(Dugme("Güncelle", 125, 70, (s, e) => Guncelle()));
        ust.Controls.Add(Dugme("Pasife Al", 235, 70, (s, e) => PasifeAl()));
        ust.Controls.Add(Dugme("Temizle", 345, 70, (s, e) => Temizle()));

        _chkSadeceAktif.Text = "Sadece aktif üyeler";
        _chkSadeceAktif.Location = new Point(480, 74);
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

    private static void Kutu(TextBox kutu, int x, int y)
    {
        kutu.Location = new Point(x, y);
        kutu.Width = 170;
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

    private void Listele()
    {
        _uyeler = _servis.Listele(_chkSadeceAktif.Checked).ToList();

        _tablo.DataSource = _uyeler
            .Select(u => new
            {
                u.Ad,
                u.Soyad,
                u.Telefon,
                Durum = u.Aktif ? "Aktif" : "Pasif"
            })
            .ToList();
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

    private void Ekle()
    {
        try
        {
            _servis.Ekle(_txtAd.Text, _txtSoyad.Text, _txtTelefon.Text);
            Listele();
            Temizle();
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
            _servis.Guncelle(uye, _txtAd.Text, _txtSoyad.Text, _txtTelefon.Text);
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
            _servis.PasifeAl(uye);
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
        _tablo.ClearSelection();
        _tablo.CurrentCell = null;
    }

    private static void Hata(string mesaj)
    {
        MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}