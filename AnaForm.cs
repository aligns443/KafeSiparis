using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace KafeSiparis
{
    // Tek bir sipariş satırını tutan basit sınıf
    public class SiparisKalemi
    {
        public int MasaNo;
        public string UrunAdi = "";
        public int Adet;
        public decimal BirimFiyat;
    }

    public class AnaForm : Form
    {
        // Tüm masaların siparişlerini tek listede tutuyoruz
        private List<SiparisKalemi> siparisler = new List<SiparisKalemi>();

        private string[] urunAdlari = { "Türk Kahvesi", "Filtre Kahve", "Çay", "Kaşarlı Tost", "Cheesecake", "Limonata", "Su" };
        private decimal[] urunFiyatlari = { 85, 110, 35, 135, 160, 95, 20 };

        private Button[] masaButonlari = new Button[8];
        private ComboBox cmbMenu;
        private NumericUpDown numAdet;
        private DataGridView dgvAdisyon;
        private Label lblSeciliMasa;
        private Label lblMasaToplam;
        private Label lblGunlukKasa;

        private int seciliMasaNo = 1;
        private decimal gunlukKasa = 0;

        public AnaForm()
        {
            FormuHazirla();
            Load += delegate { EkraniYenile(); };
        }

        // Ekrandaki kutuları ve butonları oluşturur
        private void FormuHazirla()
        {
            Text = "Kafe Masa ve Adisyon Paneli";
            Size = new Size(920, 560);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);

            Label lblBaslik = new Label();
            lblBaslik.Text = "Kafe Masa ve Sipariş Takip Paneli";
            lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(15, 76, 92);
            lblBaslik.Location = new Point(20, 15);
            lblBaslik.AutoSize = true;
            Controls.Add(lblBaslik);

            lblGunlukKasa = new Label();
            lblGunlukKasa.Text = "Günlük Kasa: 0,00 TL";
            lblGunlukKasa.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGunlukKasa.ForeColor = Color.SeaGreen;
            lblGunlukKasa.Location = new Point(660, 19);
            lblGunlukKasa.AutoSize = true;
            Controls.Add(lblGunlukKasa);

            // Sol taraf: 8 masa butonu
            GroupBox grpMasalar = new GroupBox();
            grpMasalar.Text = "Masalar (Yeşil: Boş / Turuncu: Dolu)";
            grpMasalar.Location = new Point(20, 58);
            grpMasalar.Size = new Size(290, 440);
            Controls.Add(grpMasalar);

            for (int i = 0; i < 8; i++)
            {
                int masaNo = i + 1;
                int satir = i / 2;
                int sutun = i % 2;

                Button btn = new Button();
                btn.Text = "Masa " + masaNo + "\nBoş";
                btn.Location = new Point(16 + sutun * 132, 30 + satir * 98);
                btn.Size = new Size(122, 86);
                btn.FlatStyle = FlatStyle.Flat;
                btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                btn.Tag = masaNo;
                btn.Click += MasaButon_Click;
                masaButonlari[i] = btn;
                grpMasalar.Controls.Add(btn);
            }

            // Sağ taraf: sipariş ekleme ve hesap
            GroupBox grpSiparis = new GroupBox();
            grpSiparis.Text = "Adisyon İşlemleri";
            grpSiparis.Location = new Point(328, 58);
            grpSiparis.Size = new Size(556, 440);
            Controls.Add(grpSiparis);

            lblSeciliMasa = new Label();
            lblSeciliMasa.Text = "Seçili Masa: Masa 1";
            lblSeciliMasa.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblSeciliMasa.ForeColor = Color.FromArgb(15, 76, 92);
            lblSeciliMasa.Location = new Point(16, 26);
            lblSeciliMasa.AutoSize = true;
            grpSiparis.Controls.Add(lblSeciliMasa);

            Label lblUrun = new Label { Text = "Ürün:", Location = new Point(16, 62), AutoSize = true };
            grpSiparis.Controls.Add(lblUrun);

            cmbMenu = new ComboBox();
            cmbMenu.Location = new Point(16, 84);
            cmbMenu.Width = 240;
            cmbMenu.DropDownStyle = ComboBoxStyle.DropDownList;
            for (int i = 0; i < urunAdlari.Length; i++)
            {
                cmbMenu.Items.Add(urunAdlari[i] + " (" + urunFiyatlari[i] + " TL)");
            }
            cmbMenu.SelectedIndex = 0;
            grpSiparis.Controls.Add(cmbMenu);

            Label lblAdet = new Label { Text = "Adet:", Location = new Point(270, 62), AutoSize = true };
            grpSiparis.Controls.Add(lblAdet);

            numAdet = new NumericUpDown();
            numAdet.Location = new Point(270, 84);
            numAdet.Width = 75;
            numAdet.Minimum = 1;
            numAdet.Maximum = 50;
            numAdet.Value = 1;
            grpSiparis.Controls.Add(numAdet);

            Button btnEkle = new Button();
            btnEkle.Text = "Masaya Ekle";
            btnEkle.BackColor = Color.FromArgb(15, 76, 92);
            btnEkle.ForeColor = Color.White;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.Location = new Point(360, 82);
            btnEkle.Size = new Size(178, 30);
            btnEkle.Click += BtnEkle_Click;
            grpSiparis.Controls.Add(btnEkle);

            dgvAdisyon = new DataGridView();
            dgvAdisyon.Location = new Point(16, 126);
            dgvAdisyon.Size = new Size(522, 238);
            dgvAdisyon.BackgroundColor = Color.White;
            dgvAdisyon.ReadOnly = true;
            dgvAdisyon.AllowUserToAddRows = false;
            dgvAdisyon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAdisyon.MultiSelect = false;
            dgvAdisyon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAdisyon.Columns.Add("Urun", "Ürün");
            dgvAdisyon.Columns.Add("Adet", "Adet");
            dgvAdisyon.Columns.Add("Fiyat", "Birim Fiyat");
            dgvAdisyon.Columns.Add("Toplam", "Toplam");
            grpSiparis.Controls.Add(dgvAdisyon);

            Button btnUrunSil = new Button();
            btnUrunSil.Text = "Seçili Kalemi Sil";
            btnUrunSil.Location = new Point(16, 380);
            btnUrunSil.Size = new Size(140, 38);
            btnUrunSil.Click += BtnUrunSil_Click;
            grpSiparis.Controls.Add(btnUrunSil);

            lblMasaToplam = new Label();
            lblMasaToplam.Text = "Toplam: 0,00 TL";
            lblMasaToplam.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMasaToplam.Location = new Point(172, 387);
            lblMasaToplam.AutoSize = true;
            grpSiparis.Controls.Add(lblMasaToplam);

            Button btnHesapKapat = new Button();
            btnHesapKapat.Text = "Hesabı Kapat";
            btnHesapKapat.BackColor = Color.FromArgb(46, 125, 50);
            btnHesapKapat.ForeColor = Color.White;
            btnHesapKapat.FlatStyle = FlatStyle.Flat;
            btnHesapKapat.Location = new Point(388, 380);
            btnHesapKapat.Size = new Size(150, 38);
            btnHesapKapat.Click += BtnHesapKapat_Click;
            grpSiparis.Controls.Add(btnHesapKapat);
        }

        // Masa butonuna tıklanınca seçili masayı değiştirir
        private void MasaButon_Click(object sender, EventArgs e)
        {
            Button tiklanan = (Button)sender;
            seciliMasaNo = (int)tiklanan.Tag;
            EkraniYenile();
        }

        // Seçili masaya ürün ekler
        public void MasayaUrunEkle(int masaNo, int urunIndeks, int adet)
        {
            string ad = urunAdlari[urunIndeks];
            decimal fiyat = urunFiyatlari[urunIndeks];

            // Aynı masada aynı ürün zaten varsa adedini artır
            for (int i = 0; i < siparisler.Count; i++)
            {
                if (siparisler[i].MasaNo == masaNo && siparisler[i].UrunAdi == ad)
                {
                    siparisler[i].Adet += adet;
                    EkraniYenile();
                    return;
                }
            }

            SiparisKalemi yeni = new SiparisKalemi();
            yeni.MasaNo = masaNo;
            yeni.UrunAdi = ad;
            yeni.Adet = adet;
            yeni.BirimFiyat = fiyat;
            siparisler.Add(yeni);
            EkraniYenile();
        }

        // Ekle butonuna basınca seçili ürünü masaya ekler
        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (cmbMenu.SelectedIndex < 0) return;
            MasayaUrunEkle(seciliMasaNo, cmbMenu.SelectedIndex, (int)numAdet.Value);
            numAdet.Value = 1;
        }

        // Seçili satırı adisyondan siler
        private void BtnUrunSil_Click(object sender, EventArgs e)
        {
            if (dgvAdisyon.SelectedRows.Count == 0) return;
            string silinecekUrun = dgvAdisyon.SelectedRows[0].Cells[0].Value.ToString();

            for (int i = 0; i < siparisler.Count; i++)
            {
                if (siparisler[i].MasaNo == seciliMasaNo && siparisler[i].UrunAdi == silinecekUrun)
                {
                    siparisler.RemoveAt(i);
                    break;
                }
            }
            EkraniYenile();
        }

        // Masanın hesabını kapatıp günlük kasaya ekler
        private void BtnHesapKapat_Click(object sender, EventArgs e)
        {
            decimal toplam = MasaToplamHesapla(seciliMasaNo);
            if (toplam == 0)
            {
                MessageBox.Show("Bu masada aktif sipariş yok.", "Bilgi");
                return;
            }

            gunlukKasa += toplam;
            for (int i = siparisler.Count - 1; i >= 0; i--)
            {
                if (siparisler[i].MasaNo == seciliMasaNo)
                {
                    siparisler.RemoveAt(i);
                }
            }

            EkraniYenile();
            MessageBox.Show("Masa " + seciliMasaNo + " hesabı kapatıldı: " + toplam.ToString("N2") + " TL", "Ödeme Alındı");
        }

        // Belirli bir masanın toplam tutarını hesaplar
        private decimal MasaToplamHesapla(int masaNo)
        {
            decimal toplam = 0;
            for (int i = 0; i < siparisler.Count; i++)
            {
                if (siparisler[i].MasaNo == masaNo)
                {
                    toplam += siparisler[i].Adet * siparisler[i].BirimFiyat;
                }
            }
            return toplam;
        }

        // Masa renklerini ve tabloyu günceller
        private void EkraniYenile()
        {
            lblSeciliMasa.Text = "Seçili Masa: Masa " + seciliMasaNo;
            lblGunlukKasa.Text = "Günlük Kasa: " + gunlukKasa.ToString("N2") + " TL";

            for (int i = 0; i < 8; i++)
            {
                int masaNo = i + 1;
                decimal tutar = MasaToplamHesapla(masaNo);

                if (tutar > 0)
                {
                    masaButonlari[i].Text = "Masa " + masaNo + "\n" + tutar.ToString("N2") + " TL";
                    masaButonlari[i].BackColor = Color.FromArgb(255, 224, 178);
                }
                else
                {
                    masaButonlari[i].Text = "Masa " + masaNo + "\nBoş";
                    masaButonlari[i].BackColor = Color.FromArgb(225, 245, 232);
                }
            }

            dgvAdisyon.Rows.Clear();
            for (int i = 0; i < siparisler.Count; i++)
            {
                SiparisKalemi k = siparisler[i];
                if (k.MasaNo == seciliMasaNo)
                {
                    decimal satirToplam = k.Adet * k.BirimFiyat;
                    dgvAdisyon.Rows.Add(k.UrunAdi, k.Adet, k.BirimFiyat + " TL", satirToplam + " TL");
                }
            }

            lblMasaToplam.Text = "Toplam: " + MasaToplamHesapla(seciliMasaNo).ToString("N2") + " TL";
        }
    }
}
