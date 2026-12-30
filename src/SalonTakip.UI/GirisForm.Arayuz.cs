namespace SalonTakip.UI;

// Giriş ekranının görünümü burada kurulur (WinForms'taki Designer dosyası gibi); işleyiş GirisForm.cs'tedir.
public partial class GirisForm
{
    private readonly TextBox _txtKart = new();
    private readonly Panel _pnlSonuc = new();
    private readonly Label _lblSonucBaslik = new();
    private readonly Label _lblSonucDetay = new();
    private readonly TextBox _txtAra = new();
    private readonly ComboBox _cmbUye = new();

    private readonly DataGridView _tabloBugun = TabloOlustur();
    private readonly Label _lblBugunOzet = new();
    private readonly DataGridView _tabloYaklasan = TabloOlustur();

    private readonly TabControl _sekmeler = new();
    private readonly TabPage _sekmeKart = new("Giriş (kart okut)");
    private readonly TabPage _sekmeBugun = new("Bugünkü girişler");
    private readonly TabPage _sekmeYaklasan = new("Yaklaşan üyelikler");

    private void ArayuzuKur()
    {
        KartSekmesiniKur();
        BugunSekmesiniKur();
        YaklasanSekmesiniKur();

        _sekmeler.Dock = DockStyle.Fill;
        _sekmeler.TabPages.Add(_sekmeKart);
        _sekmeler.TabPages.Add(_sekmeBugun);
        _sekmeler.TabPages.Add(_sekmeYaklasan);
        // Listeler sekmeye her geçişte güncel veriyle yüklenir.
        _sekmeler.SelectedIndexChanged += SekmeDegisti;

        Controls.Add(_sekmeler);
    }

    private void KartSekmesiniKur()
    {
        _sekmeKart.Controls.Add(Etiket("Kartı okutun (kart yoksa telefon numarasını yazıp Enter'a basın)", 20, 15));

        _txtKart.Location = new Point(20, 42);
        _txtKart.Width = 420;
        _txtKart.Font = new Font("Segoe UI", 16);
        _txtKart.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                KartOkut();
            }
        };
        _sekmeKart.Controls.Add(_txtKart);

        // Turnike ekranı gibi büyük, renkli sonuç alanı.
        _pnlSonuc.Location = new Point(20, 100);
        _pnlSonuc.Size = new Size(980, 150);
        _lblSonucBaslik.Location = new Point(15, 12);
        _lblSonucBaslik.Size = new Size(940, 50);
        _lblSonucBaslik.Font = new Font("Segoe UI", 24, FontStyle.Bold);
        _lblSonucDetay.Location = new Point(15, 68);
        _lblSonucDetay.Size = new Size(940, 75);
        _lblSonucDetay.Font = new Font("Segoe UI", 13);
        _pnlSonuc.Controls.Add(_lblSonucBaslik);
        _pnlSonuc.Controls.Add(_lblSonucDetay);
        _sekmeKart.Controls.Add(_pnlSonuc);
        SonucGoster(null, "KART BEKLENİYOR", "Kartı okutun ya da telefon numarasını yazın.");

        // Kartı olmayan üye için yedek: ara, seç, Giriş Yap.
        var yedekBaslik = Etiket("Kartı yoksa üyeyi arayın", 20, 280);
        yedekBaslik.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        _sekmeKart.Controls.Add(yedekBaslik);
        _sekmeKart.Controls.Add(Etiket("Üye ara", 20, 312));
        _sekmeKart.Controls.Add(Etiket("Üye", 260, 312));

        _txtAra.Location = new Point(20, 334);
        _txtAra.Width = 220;
        _txtAra.PlaceholderText = "Ad, soyad veya telefon";
        _txtAra.TextChanged += (s, e) => ListeyiSuz();
        _sekmeKart.Controls.Add(_txtAra);

        _cmbUye.Location = new Point(260, 334);
        _cmbUye.Width = 330;
        _cmbUye.DropDownStyle = ComboBoxStyle.DropDownList;
        _sekmeKart.Controls.Add(_cmbUye);

        _sekmeKart.Controls.Add(Dugme("Giriş Yap", 610, 332, (s, e) => ElleGiris()));
    }

    private void BugunSekmesiniKur()
    {
        var ust = new Panel { Dock = DockStyle.Top, Height = 60 };
        ust.Controls.Add(Dugme("Yenile", 15, 16, (s, e) => BugunYukle()));

        _lblBugunOzet.Location = new Point(135, 22);
        _lblBugunOzet.AutoSize = true;
        _lblBugunOzet.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        ust.Controls.Add(_lblBugunOzet);

        // Fill olan tablo önce, üst panel sonra eklenir.
        _sekmeBugun.Controls.Add(_tabloBugun);
        _sekmeBugun.Controls.Add(ust);
    }

    private void YaklasanSekmesiniKur()
    {
        var ust = new Panel { Dock = DockStyle.Top, Height = 60 };
        ust.Controls.Add(Dugme("Yenile", 15, 16, (s, e) => YaklasanYukle()));
        ust.Controls.Add(Etiket("Önümüzdeki 7 gün içinde biten üyelikler (seanslı paketlerin bitiş tarihi yoktur).", 135, 22));

        _sekmeYaklasan.Controls.Add(_tabloYaklasan);
        _sekmeYaklasan.Controls.Add(ust);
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
}