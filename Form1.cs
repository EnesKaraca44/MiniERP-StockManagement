using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MiniERP_Odev.DataAccess;
using MiniERP_Odev.Entities;
using Excel = Microsoft.Office.Interop.Excel;

namespace MiniERP_Odev
{
    public partial class Form1 : Form
    {
        KategoriDal _kategoriDal = new KategoriDal();
        int _secilenId;
        UrunDal _urunDal = new UrunDal();
        int _secilenUrunId;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgwKategoriler.DataSource = _kategoriDal.GetAll();
            cbxKategoriler.DataSource = _kategoriDal.GetAll();
            cbxKategoriler.DisplayMember = "KategoriAdi";
            cbxKategoriler.ValueMember = "KategoriId";
            dgwUrunler.DataSource = _urunDal.GetUrunDetails();
            cbxUrunTuru.DataSource = Enum.GetNames(typeof(UrunTurleri));

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            Kategori yeniKategori = new Kategori
            {
                KategoriAdi = tbxKategoriAd.Text,
                Aciklama = tbxAciklama.Text,
            };
            _kategoriDal.Add(yeniKategori);
            dgwKategoriler.DataSource = _kategoriDal.GetAll();
            MessageBox.Show("Kategori başarıyla eklendi!");
            tbxKategoriAd.Clear();
            tbxAciklama.Clear();
        }

        private void dgwKategoriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            _secilenId = Convert.ToInt32(dgwKategoriler.CurrentRow.Cells[0].Value);
            tbxKategoriAd.Text = dgwKategoriler.CurrentRow.Cells[1].Value.ToString(); ;
            tbxAciklama.Text = dgwKategoriler.CurrentRow.Cells[2].Value.ToString();

        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            Kategori yenkategori = new Kategori
            {
                KategoriId = _secilenId,
                KategoriAdi = tbxKategoriAd.Text,
                Aciklama = tbxAciklama.Text
            };
            _kategoriDal.Update(yenkategori);
            dgwKategoriler.DataSource = _kategoriDal.GetAll();
            MessageBox.Show("Kategori başarıyla güncellendi!");
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            Kategori silenenkategori = new Kategori
            {
                KategoriId = _secilenId
            };
            _kategoriDal.Delete(silenenkategori);
            dgwKategoriler.DataSource = _kategoriDal.GetAll();
            MessageBox.Show("Kategori başarıylasilindi!");
            
        }

        private void btnUrunEkle_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(tbxUrunAd.Text))
            {
                MessageBox.Show("Ürün adı boş geçilemez!");
                return;

            }
            if (string.IsNullOrWhiteSpace(tbxFiyat.Text))
            {
                MessageBox.Show("Fiyat boş geçilmez");
                return;

            }
            if (string.IsNullOrWhiteSpace(tbxStok.Text))
            {
                MessageBox.Show("stok adedi boş geçilmez");
                return;
            }
            if(cbxKategoriler.SelectedValue == null)
            {
                MessageBox.Show("Kategorileri seç");
                return;
            }

            Urun urun = null;
            if(cbxUrunTuru.Text == UrunTurleri.Elektronik.ToString())
            {
                 urun = new Elektronik();
                urun.UrunTuru = UrunTurleri.Elektronik.ToString();

            }
            else if(cbxUrunTuru.Text == UrunTurleri.Giyim.ToString())
            {
                 urun =new Giyim();
                urun.UrunTuru = UrunTurleri.Giyim.ToString();
            }
            else
            {
                MessageBox.Show("Lütfen bir ürün türü seçin!");
                return; // İşlemi durdur
            }
            urun.UrunAdi = tbxUrunAd.Text;
            urun.Fiyat = Convert.ToDecimal(tbxFiyat.Text);
            urun.StokAdedi = Convert.ToInt32(tbxStok.Text);
            urun.KategoriId = Convert.ToInt32(cbxKategoriler.SelectedValue);
            _urunDal.Add(urun);
            MessageBox.Show("urun  başarıyla eklendi!");
        }

        private void dgwUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            _secilenUrunId = Convert.ToInt32(dgwUrunler.CurrentRow.Cells[0].Value);


        }

        private void btnUrunSil_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Bu ürünü silmek istediğinize eminmisiniz", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (DialogResult.Yes == cevap)
            {
                _urunDal.Delete(_secilenUrunId);


                dgwUrunler.DataSource = _urunDal.GetAll();

                MessageBox.Show("Ürün başarıyla silindi!");
            }
     
        }

        private void btnStokKritik_Click(object sender, EventArgs e)
        {
            dgwUrunler.DataSource = _urunDal.GetUrunDetails().Where(p => p.StokAdedi < 20).ToList();

        }

        private void btnPahali_Click(object sender, EventArgs e)
        {
            dgwUrunler.DataSource = _urunDal.GetUrunDetails().OrderByDescending(p => p.Fiyat).ToList();
        }

        private void btnTumu_Click(object sender, EventArgs e)
        {
            dgwUrunler.DataSource = _urunDal.GetUrunDetails();

        }

        private void tbxAra_TextChanged(object sender, EventArgs e)
        {
            string aranan = tbxAra.Text.ToLower();

            // 2. Veritabanından çekilen listede arama yap (Contains: İçeriyor mu?)
            // "p" her bir ürünü temsil eder. Ürünün adını küçük harfe çevirip içinde aranan kelime var mı diye bakıyoruz.
            var filitreliListe = _urunDal.GetUrunDetails()
                .Where(p => p.UrunAdi.ToLower().Contains(aranan))
                .ToList();

            // 3. Filtrelenmiş listeyi tabloya bas
            dgwUrunler.DataSource = filitreliListe;
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            // 1. Excel Uygulamasını Arka Planda Başlat
            Excel.Application excelDosyasi = new Excel.Application();

            // 2. Excel Görünür Olsun (İstersen işlem bitince true yapabilirsin)
            excelDosyasi.Visible = true;

            // 3. Yeni bir Kitap ve Sayfa Oluştur
            object Missing = Type.Missing;
            Excel.Workbook kitap = excelDosyasi.Workbooks.Add(Missing);
            Excel.Worksheet sayfa = (Excel.Worksheet)kitap.Sheets[1];
            // --- BAŞLIKLARI YAZMA ---
            // Grid'deki sütun sayısı kadar dön
            for (int i = 0; i < dgwUrunler.Columns.Count; i++)
            {
                // Excel'de hücreler [Satır, Sütun] diye başlar ve 1'den başlar (C# gibi 0 değil!)
                // 1. Satırın, (i+1). sütununa başlığı yaz
                Excel.Range baslik = (Excel.Range)sayfa.Cells[1, i + 1];
                baslik.Value2 = dgwUrunler.Columns[i].HeaderText;
            }

            // --- VERİLERİ YAZMA ---
            // Satırlar içinde dön (Grid'deki satır sayısı kadar)
            for (int i = 0; i < dgwUrunler.Rows.Count; i++)
            {
                // Sütunlar içinde dön
                for (int j = 0; j < dgwUrunler.Columns.Count; j++)
                {
                    // Excel'de veriler 2. satırdan başlar (1. satır başlık çünkü)
                    Excel.Range hucre = (Excel.Range)sayfa.Cells[i + 2, j + 1];

                    // Grid'deki veriyi alıp Excel'e yaz
                    hucre.Value2 = dgwUrunler.Rows[i].Cells[j].Value;
                }
            }
        }
    }
}
