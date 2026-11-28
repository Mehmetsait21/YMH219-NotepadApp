namespace NotepadApp
{
    public partial class Form1 : Form
    {
        private readonly NotDeposu depo = new NotDeposu();
        private Not? seciliNot;            // null ise yeni not yazýlýyor
        private bool listeGuncelleniyor;   // liste yenilenirken seçim olayýný yok saymak için

        public Form1()
        {
            InitializeComponent();

            // Olay baðlantýlarý
            Load += Form1_Load;
            FormClosing += Form1_FormClosing;
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;
            txtArama.TextChanged += (s, e) => ListeyiYenile();
            btnYeni.Click += btnYeni_Click;
            btnKaydet.Click += btnKaydet_Click;
            btnSil.Click += btnSil_Click;
            btnDisaAktar.Click += btnDisaAktar_Click;
            yeniMenu.Click += btnYeni_Click;
            kaydetMenu.Click += btnKaydet_Click;
            disaAktarMenu.Click += btnDisaAktar_Click;
            cikisMenu.Click += (s, e) => Close();
        }

        // Uygulama açýlýnca notlarý dosyadan otomatik yükle
        private void Form1_Load(object? sender, EventArgs e)
        {
            string? hata = depo.Yukle();
            if (hata != null)
                MessageBox.Show(hata, "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            ListeyiYenile();
            FormuTemizle();
            DurumYaz($"{depo.Notlar.Count} not yüklendi.");
        }

        // Kapanýrken son durumu kaydet
        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            DosyayaKaydet();
        }

        // Listeyi arama kutusuna göre filtreleyip yeniden doldurur
        private void ListeyiYenile()
        {
            string aranan = txtArama.Text.Trim();
            var gosterilecek = depo.Notlar
                .Where(n => aranan == "" ||
                            n.Baslik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                            n.Icerik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase))
                .OrderByDescending(n => n.DuzenlemeTarihi)
                .ToList();

            listeGuncelleniyor = true;
            lstNotlar.BeginUpdate();
            lstNotlar.Items.Clear();
            foreach (var not in gosterilecek)
                lstNotlar.Items.Add(not);
            if (seciliNot != null && gosterilecek.Contains(seciliNot))
                lstNotlar.SelectedItem = seciliNot;
            lstNotlar.EndUpdate();
            listeGuncelleniyor = false;
        }

        private void lstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (listeGuncelleniyor) return;
            if (lstNotlar.SelectedItem is Not not)
            {
                seciliNot = not;
                txtBaslik.Text = not.Baslik;
                rtbIcerik.Text = not.Icerik;
                TarihGoster();
            }
        }

        private void btnYeni_Click(object? sender, EventArgs e)
        {
            FormuTemizle();
            txtBaslik.Focus();
            DurumYaz("Yeni not yazabilirsiniz.");
        }

        // Yeni notu ekler ya da seçili notu günceller
        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            string baslik = txtBaslik.Text.Trim();
            if (baslik == "")
            {
                MessageBox.Show("Lütfen bir baþlýk girin.", "Eksik bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtBaslik.Focus();
                return;
            }

            if (seciliNot == null)
            {
                seciliNot = new Not { Baslik = baslik, Icerik = rtbIcerik.Text };
                depo.Notlar.Add(seciliNot);
                DurumYaz("Yeni not eklendi.");
            }
            else
            {
                seciliNot.Baslik = baslik;
                seciliNot.Icerik = rtbIcerik.Text;
                seciliNot.DuzenlemeTarihi = DateTime.Now;
                DurumYaz("Not güncellendi.");
            }

            DosyayaKaydet();   // Her iþlemden sonra otomatik kaydet
            ListeyiYenile();
            TarihGoster();
        }

        private void btnSil_Click(object? sender, EventArgs e)
        {
            if (seciliNot == null)
            {
                MessageBox.Show("Silmek için listeden bir not seçin.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var cevap = MessageBox.Show($"\"{seciliNot.Baslik}\" notu silinsin mi?", "Silme onayý",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            depo.Notlar.Remove(seciliNot);
            DosyayaKaydet();
            FormuTemizle();
            ListeyiYenile();
            DurumYaz("Not silindi.");
        }

        private void btnDisaAktar_Click(object? sender, EventArgs e)
        {
            if (seciliNot == null)
            {
                MessageBox.Show("Dýþa aktarmak için önce bir not seçin veya kaydedin.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Baþlýktaki dosya adýnda kullanýlamayan karakterleri temizle
            string dosyaAdi = string.Concat(seciliNot.Baslik.Split(Path.GetInvalidFileNameChars()));

            using var dialog = new SaveFileDialog
            {
                Filter = "Metin dosyasý (*.txt)|*.txt",
                FileName = dosyaAdi + ".txt"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                depo.TxtOlarakAktar(seciliNot, dialog.FileName);
                DurumYaz("Not dýþa aktarýldý: " + dialog.FileName);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya yazýlamadý: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DosyayaKaydet()
        {
            try
            {
                depo.Kaydet();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Notlar kaydedilemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormuTemizle()
        {
            seciliNot = null;
            lstNotlar.ClearSelected();
            txtBaslik.Clear();
            rtbIcerik.Clear();
            lblTarih.Text = "Yeni not";
        }

        private void TarihGoster()
        {
            if (seciliNot == null)
            {
                lblTarih.Text = "Yeni not";
                return;
            }
            lblTarih.Text = $"Oluþturma: {seciliNot.OlusturmaTarihi:dd.MM.yyyy HH:mm}   •   " +
                            $"Son düzenleme: {seciliNot.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
        }

        private void DurumYaz(string mesaj) => lblDurum.Text = mesaj;
    }
}
