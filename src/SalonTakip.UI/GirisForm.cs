using SalonTakip.BLL;
using SalonTakip.Entities;

namespace SalonTakip.UI;

public partial class GirisForm : Form
{
    private readonly UygulamaServisleri _servisler;
    private List<Uye> _tumUyeler = new();
    private List<Uye> _uyeler = new();

    public GirisForm(UygulamaServisleri servisler)
    {
        _servisler = servisler;

        Text = "Giriş";
        Size = new Size(1050, 560);
        StartPosition = FormStartPosition.CenterParent;

        ArayuzuKur();
        UyeleriYukle();
        Shown += (s, e) => _txtKart.Focus();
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

    // Yedek arama: yazıya uyan üyeler listeye yüklenir, tek sonuç kalırsa otomatik seçilir.
    private void ListeyiSuz()
    {
        _uyeler = UyeServisi.Suz(_tumUyeler, _txtAra.Text).ToList();

        _cmbUye.Items.Clear();
        foreach (var uye in _uyeler)
            _cmbUye.Items.Add($"{uye.AdSoyad} - {uye.Telefon}" + (uye.Aktif ? "" : " (Pasif)"));

        if (_uyeler.Count == 1)
            _cmbUye.SelectedIndex = 0;
    }

    private void SekmeDegisti(object? sender, EventArgs e)
    {
        if (_sekmeler.SelectedTab == _sekmeBugun)
            BugunYukle();
        else if (_sekmeler.SelectedTab == _sekmeYaklasan)
            YaklasanYukle();
        else
            _txtKart.Focus();
    }

    // Kart okuyucu kodu klavye gibi yazıp Enter'a basar; elle yazılan kod da aynı yoldan geçer.
    private void KartOkut()
    {
        string kod = _txtKart.Text.Trim();
        _txtKart.Clear();
        if (kod.Length == 0)
            return;

        Bekletmeli(() =>
        {
            try
            {
                Uye? uye = _servisler.Uyeler.TelefonlaBul(kod);
                if (uye == null)
                    SonucGoster(false, "KAYITLI ÜYE YOK", $"Okutulan kod: {kod}");
                else
                    GirisDene(uye);
            }
            catch (Exception ex)
            {
                SonucGoster(false, "İŞLEM YAPILAMADI", FormYardimcisi.HataMesaji(ex));
            }
        });

        _txtKart.Focus();
    }

    private void ElleGiris()
    {
        int sira = _cmbUye.SelectedIndex;
        if (sira < 0 || sira >= _uyeler.Count)
        {
            Hata("Önce listeden bir üye seçin.");
            return;
        }

        Bekletmeli(() => GirisDene(_uyeler[sira]));
        _txtAra.Clear();
        _txtKart.Focus();
    }

    // Girişi dener; kabul ya da ret sonucu büyük panelde gösterilir.
    private void GirisDene(Uye uye)
    {
        try
        {
            _servisler.Girisler.GirisYap(uye, DateTime.Now);
            UyelikOzeti? ozet = _servisler.Satislar.Ozet(uye, DateTime.Now);
            SonucGoster(true, "GİRİŞ KABUL", $"{uye.AdSoyad}\n{OzetMetni(ozet)}");
        }
        catch (InvalidOperationException ex)
        {
            SonucGoster(false, "GİRİŞ REDDEDİLDİ", $"{uye.AdSoyad}\n{ex.Message}");
        }
        catch (Exception ex)
        {
            SonucGoster(false, "İŞLEM YAPILAMADI", FormYardimcisi.HataMesaji(ex));
        }
    }

    // kabul: true yeşil, false kırmızı, null bekleme durumu (gri).
    private void SonucGoster(bool? kabul, string baslik, string detay)
    {
        _pnlSonuc.BackColor = kabul switch
        {
            true => Color.SeaGreen,
            false => Color.Firebrick,
            null => Color.LightGray
        };

        Color yazi = kabul == null ? Color.Black : Color.White;
        _lblSonucBaslik.ForeColor = yazi;
        _lblSonucDetay.ForeColor = yazi;
        _lblSonucBaslik.Text = baslik;
        _lblSonucDetay.Text = detay;
    }

    private static string OzetMetni(UyelikOzeti? ozet)
    {
        if (ozet == null)
            return "";

        string kalan;
        if (!ozet.Aktif)
            kalan = "giriş hakkı kalmadı";
        else if (ozet.KalanSeans.HasValue)
            kalan = $"{ozet.KalanSeans} seans kaldı";
        else if (ozet.KalanGun.HasValue)
            kalan = $"{ozet.KalanGun} gün kaldı";
        else
            kalan = "";

        return $"{ozet.PaketAdi}  |  {kalan}  |  Kalan borç: {ozet.KalanBorc:N2} TL";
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

    private void BugunYukle()
    {
        Bekletmeli(() =>
        {
            try
            {
                var liste = _servisler.Girisler.GunlukGirisler(DateTime.Today)
                                      .OrderByDescending(g => g.GirisZamani)
                                      .ToList();

                _tabloBugun.DataSource = liste
                    .Select(g => new
                    {
                        Saat = g.GirisZamani.ToString("HH:mm:ss"),
                        Uye = g.Uyelik.Uye.AdSoyad,
                        Paket = g.Uyelik.Paket.Ad
                    })
                    .ToList();

                Baslik(_tabloBugun, "Uye", "Üye");
                _lblBugunOzet.Text = $"Bugün {liste.Count} giriş yapıldı.";
            }
            catch (Exception ex)
            {
                Hata(FormYardimcisi.HataMesaji(ex));
            }
        });
    }

    private void YaklasanYukle()
    {
        Bekletmeli(() =>
        {
            try
            {
                var bugun = DateTime.Today;

                _tabloYaklasan.DataSource = _servisler.Girisler.YaklasanUyelikler(bugun)
                    .Select(u => new
                    {
                        Uye = u.Uye.AdSoyad,
                        Paket = u.Paket.Ad,
                        Bitis = u.BitisTarihi!.Value.ToString("dd.MM.yyyy"),
                        Kalan = (u.BitisTarihi!.Value.Date - bugun).Days + " gün"
                    })
                    .ToList();

                Baslik(_tabloYaklasan, "Uye", "Üye");
                Baslik(_tabloYaklasan, "Bitis", "Bitiş");
            }
            catch (Exception ex)
            {
                Hata(FormYardimcisi.HataMesaji(ex));
            }
        });
    }
}