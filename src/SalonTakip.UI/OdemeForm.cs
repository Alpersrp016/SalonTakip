 using SalonTakip.BLL;
using SalonTakip.Entities;

namespace SalonTakip.UI;

public class OdemeForm : Form
{
    private readonly UygulamaServisleri _servisler;
    private List<Uye> _tumUyeler = new();
    private List<Uye> _uyeler = new();
    private List<(Uyelik Uyelik, Taksit Taksit)> _satirlar = new();

    private readonly TextBox _txtAra = new();
    private readonly ComboBox _cmbUye = new();
    private readonly Label _lblBorc = new();
    private readonly DataGridView _tabloTaksit = TabloOlustur();
    private readonly DataGridView _tabloGecikme = TabloOlustur();
    private readonly Label _lblGecikmeOzet = new();
    private readonly TabControl _sekmeler = new();
    private readonly TabPage _sekmeGecikme = new("Gecikmiş taksitler");

    public OdemeForm(UygulamaServisleri servisler)
    {
        _servisler = servisler;

        Text = "Ödemeler";
        Size = new Size(900, 520);
        StartPosition = FormStartPosition.CenterParent;

        ArayuzuKur();
        UyeleriYukle();
    }

    private void ArayuzuKur()
    {
        // Taksitler sekmesi: üstte üye arama ve seçimi, borç; altta taksit tablosu.
        var sekmeTaksit = new TabPage("Taksitler");
        var ustTaksit = new Panel { Dock = DockStyle.Top, Height = 100 };

        ustTaksit.Controls.Add(Etiket("Üye ara", 15, 10));
        ustTaksit.Controls.Add(Etiket("Üye", 250, 10));

        _txtAra.Location = new Point(15, 32);
        _txtAra.Width = 220;
        _txtAra.PlaceholderText = "Ad, soyad veya telefon";
        _txtAra.TextChanged += (s, e) => ListeyiSuz();
        ustTaksit.Controls.Add(_txtAra);

        _cmbUye.Location = new Point(250, 32);
        _cmbUye.Width = 320;
        _cmbUye.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbUye.SelectedIndexChanged += (s, e) => TaksitleriYukle();
        ustTaksit.Controls.Add(_cmbUye);

        _lblBorc.Text = "Üye seçin.";
        _lblBorc.Location = new Point(600, 36);
        _lblBorc.AutoSize = true;
        _lblBorc.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        ustTaksit.Controls.Add(_lblBorc);

        ustTaksit.Controls.Add(Dugme("Taksiti Öde", 15, 62, (s, e) => Ode()));

        // Fill olan tablo önce, üst panel sonra eklenir.
        sekmeTaksit.Controls.Add(_tabloTaksit);
        sekmeTaksit.Controls.Add(ustTaksit);

        // Gecikmiş taksitler sekmesi: tüm üyelerin gecikmiş taksitleri tek listede.
        var ustGecikme = new Panel { Dock = DockStyle.Top, Height = 60 };
        ustGecikme.Controls.Add(Dugme("Yenile", 15, 16, (s, e) => GecikmisYukle()));

        _lblGecikmeOzet.Location = new Point(135, 22);
        _lblGecikmeOzet.AutoSize = true;
        _lblGecikmeOzet.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        ustGecikme.Controls.Add(_lblGecikmeOzet);

        _sekmeGecikme.Controls.Add(_tabloGecikme);
        _sekmeGecikme.Controls.Add(ustGecikme);

        _sekmeler.Dock = DockStyle.Fill;
        _sekmeler.TabPages.Add(sekmeTaksit);
        _sekmeler.TabPages.Add(_sekmeGecikme);
        // Gecikmiş listesi sekmeye her geçişte güncel veriyle yüklenir.
        _sekmeler.SelectedIndexChanged += (s, e) =>
        {
            if (_sekmeler.SelectedTab == _sekmeGecikme)
                GecikmisYukle();
        };

        Controls.Add(_sekmeler);
    }

    private static DataGridView TabloOlustur()
    {
        return new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            MultiSelect = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
    }

    private static Label Etiket(string metin, int x, int y)
    {
        return new Label { Text = metin, Location = new Point(x, y), AutoSize = true };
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

    // Sütun başlığını okunaklı yazar (özellik adlarında Türkçe karakter ve boşluk olmaz).
    private static void Baslik(DataGridView tablo, string alan, string metin)
    {
        if (tablo.Columns[alan] is DataGridViewColumn sutun)
            sutun.HeaderText = metin;
    }

    private static void Hata(string mesaj)
    {
        MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    // Veritabanından okuma birkaç saniye sürebildiği için bu sürede bekleme imleci gösterilir.
    private void Bekletmeli(Action islem)
    {
        UseWaitCursor = true;
        try
        {
            islem();
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void UyeleriYukle()
    {
        try
        {
            _tumUyeler = _servisler.Uyeler.Listele().ToList();
            ListeyiSuz();
        }
        catch (Exception ex)
        {
            Hata(FormYardimcisi.HataMesaji(ex));
        }
    }

    // Arama kutusundaki yazıya uyan üyeleri listeye yükler. Tek sonuç kalırsa otomatik seçilir.
    private void ListeyiSuz()
    {
        _uyeler = UyeServisi.Suz(_tumUyeler, _txtAra.Text).ToList();

        _cmbUye.Items.Clear();
        foreach (var uye in _uyeler)
            _cmbUye.Items.Add($"{uye.AdSoyad} - {uye.Telefon}" + (uye.Aktif ? "" : " (Pasif)"));

        // Liste değişince önceki üyenin taksitleri ekranda kalmasın (yanlış üyeye ödeme alınmasın).
        _satirlar = new List<(Uyelik Uyelik, Taksit Taksit)>();
        _tabloTaksit.DataSource = null;
        _lblBorc.Text = "Üye seçin.";

        if (_uyeler.Count == 1)
            _cmbUye.SelectedIndex = 0; // seçim taksitleri yükler
    }

    // Seçilen üyenin tüm üyeliklerinin taksitlerini tek tabloda gösterir.
    private void TaksitleriYukle()
    {
        int sira = _cmbUye.SelectedIndex;
        if (sira < 0 || sira >= _uyeler.Count)
            return;

        Bekletmeli(() =>
        {
            try
            {
                var uyelikler = _servisler.Uyelikler.UyeninUyelikleri(_uyeler[sira]);

                var satirlar = new List<(Uyelik Uyelik, Taksit Taksit)>();
                decimal toplamBorc = 0m;
                foreach (var uyelik in uyelikler)
                {
                    foreach (var taksit in _servisler.Odemeler.Taksitler(uyelik))
                        satirlar.Add((uyelik, taksit));

                    toplamBorc += _servisler.Odemeler.KalanBorc(uyelik);
                }
                _satirlar = satirlar;

                var bugun = DateTime.Today;
                _tabloTaksit.DataSource = _satirlar
                    .Select(x => new
                    {
                        Paket = $"{x.Uyelik.Paket.Ad} ({x.Uyelik.BaslangicTarihi:dd.MM.yyyy})",
                        TaksitNo = x.Taksit.TaksitNo,
                        Tutar = x.Taksit.Tutar.ToString("N2") + " TL",
                        Vade = x.Taksit.VadeTarihi.ToString("dd.MM.yyyy"),
                        Durum = x.Taksit.OdendiMi ? "Ödendi" : x.Taksit.GeciktiMi(bugun) ? "Gecikti" : "Bekliyor",
                        OdemeTarihi = x.Taksit.OdemeTarihi?.ToString("dd.MM.yyyy") ?? ""
                    })
                    .ToList();

                Baslik(_tabloTaksit, "TaksitNo", "Taksit No");
                Baslik(_tabloTaksit, "OdemeTarihi", "Ödeme Tarihi");

                // Gecikmiş taksitler kırmızı yazılır.
                for (int i = 0; i < _satirlar.Count; i++)
                {
                    var taksit = _satirlar[i].Taksit;
                    if (!taksit.OdendiMi && taksit.GeciktiMi(bugun))
                        _tabloTaksit.Rows[i].DefaultCellStyle.ForeColor = Color.Firebrick;
                }

                _lblBorc.Text = uyelikler.Count == 0
                    ? "Bu üyenin üyeliği yok."
                    : $"Toplam kalan borç: {toplamBorc:N2} TL";
            }
            catch (Exception ex)
            {
                Hata(FormYardimcisi.HataMesaji(ex));
            }
        });
    }

    private void Ode()
    {
        int sira = _tabloTaksit.CurrentRow?.Index ?? -1;
        if (sira < 0 || sira >= _satirlar.Count)
        {
            Hata("Önce listeden bir taksit seçin.");
            return;
        }

        var (uyelik, taksit) = _satirlar[sira];
        if (taksit.OdendiMi)
        {
            Hata("Bu taksit zaten ödenmiş.");
            return;
        }

        var cevap = MessageBox.Show(
            $"{uyelik.Uye.AdSoyad}, {taksit.TaksitNo}. taksit ({taksit.Tutar:N2} TL) bugün ödendi olarak kaydedilsin mi?",
            "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes)
            return;

        try
        {
            _servisler.Odemeler.Ode(uyelik, taksit.TaksitNo, taksit.Tutar, DateTime.Today);
        }
        catch (Exception ex)
        {
            Hata(FormYardimcisi.HataMesaji(ex));
            return;
        }

        TaksitleriYukle();
    }

    private void GecikmisYukle()
    {
        Bekletmeli(() =>
        {
            try
            {
                var liste = _servisler.Odemeler.GecikmisTaksitBilgileri(DateTime.Today);

                _tabloGecikme.DataSource = liste
                    .Select(b => new
                    {
                        Uye = b.UyeAdSoyad,
                        Paket = b.PaketAdi,
                        TaksitNo = b.TaksitNo,
                        Tutar = b.Tutar.ToString("N2") + " TL",
                        Vade = b.VadeTarihi.ToString("dd.MM.yyyy"),
                        Gecikme = b.GecikmeGunu + " gün"
                    })
                    .ToList();

                Baslik(_tabloGecikme, "Uye", "Üye");
                Baslik(_tabloGecikme, "TaksitNo", "Taksit No");

                decimal toplamGecikmis = liste.Sum(b => b.Tutar);
                _lblGecikmeOzet.Text = liste.Count == 0
                    ? "Gecikmiş taksit yok."
                    : $"{liste.Count} gecikmiş taksit, toplam {toplamGecikmis:N2} TL";
            }
            catch (Exception ex)
            {
                Hata(FormYardimcisi.HataMesaji(ex));
            }
        });
    }
}