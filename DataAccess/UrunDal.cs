using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using MiniERP_Odev.Entities;

namespace MiniERP_Odev.DataAccess
{
    public class UrunDal
    {

        
        SqlConnection baglanti = new SqlConnection(@"Server=. Database=MiniERP_Db; Integrated Security=True;");

        public void Add(Urun urun)
        {
            if(baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
            }
            SqlCommand komut = new SqlCommand("sp_UrunEkle", baglanti);
            komut.CommandType = CommandType.StoredProcedure;
            komut.Parameters.AddWithValue("@UrunAdi", urun.UrunAdi);
            komut.Parameters.AddWithValue("@Fiyat", urun.Fiyat);
            komut.Parameters.AddWithValue("@StokAdedi", urun.StokAdedi);
            komut.Parameters.AddWithValue("@UrunTuru", urun.UrunTuru);
            komut.Parameters.AddWithValue("@KategoriId", urun.KategoriId);
            komut.ExecuteNonQuery();
            baglanti.Close();


        }
        public List<Urun> GetAll()
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
            }
            SqlCommand komut = new SqlCommand("Select * from Urunler", baglanti);
            SqlDataReader reader = komut.ExecuteReader();
            List<Urun> urunler = new List<Urun>();
            while (reader.Read())
            {
                string tur = reader["UrunTuru"].ToString();
                Urun urun = null;
                if (tur == "Elektronik")
                {
                    urun = new Elektronik();

                }
                else if (tur == "Giyim")
                {
                    urun = new Giyim();
                }
                urun.UrunId = Convert.ToInt32(reader["UrunId"]);
                urun.UrunAdi = reader["UrunAdi"].ToString();
                urun.Fiyat = Convert.ToDecimal(reader["Fiyat"]);
                urun.StokAdedi = Convert.ToInt32(reader["StokAdedi"]);
                urun.KategoriId = Convert.ToInt32(reader["KategoriId"]);
                urun.UrunTuru = reader["UrunTuru"].ToString(); 
                urunler.Add(urun);
            }
            reader.Close();
            baglanti.Close();
            return urunler;
        }
        public void Delete(int id)
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
            }
            SqlCommand komut = new SqlCommand("sp_UrunSİL", baglanti);
            komut.CommandType =CommandType.StoredProcedure;
            komut.Parameters.AddWithValue("@UrunId", id);
            komut.ExecuteNonQuery();
            baglanti.Close() ;
        }

        public void Update(Urun urun)
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
            }
            SqlCommand komut = new SqlCommand("sp_UrunGuncelle ", baglanti);
            komut.CommandType = CommandType.StoredProcedure;
            komut.Parameters.AddWithValue("@UrunAdi", urun.UrunAdi);
            komut.Parameters.AddWithValue("@Fiyat", urun.Fiyat);
            komut.Parameters.AddWithValue("@StokAdedi", urun.StokAdedi);
            komut.Parameters.AddWithValue("@KategoriId", urun.KategoriId);
            komut.Parameters.AddWithValue("@UrunTuru", urun.UrunTuru);
            komut.Parameters.AddWithValue("@UrunId", urun.UrunId);

            komut.ExecuteNonQuery();
            baglanti.Close();
        }
        public List<UrunDetay> GetUrunDetails()
        {

            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
            }
            SqlCommand komut = new SqlCommand("Select u.UrunId, u.UrunAdi, u.Fiyat, u.StokAdedi, u.UrunTuru, k.KategoriAdi from Urunler u inner join Kategoriler k on u.KategoriId =k.KategoriId", baglanti);
            SqlDataReader reader = komut.ExecuteReader();
            List<UrunDetay> urundetaylar = new List<UrunDetay>();
            while (reader.Read())
            {
                UrunDetay detay = new UrunDetay();

                // 2. Kutunun içini doldur (Veritabanından okuyup nesneye aktar)
                detay.UrunId = Convert.ToInt32(reader["UrunId"]);
                detay.UrunAdi = reader["UrunAdi"].ToString();
                detay.Fiyat = Convert.ToDecimal(reader["Fiyat"]);
                detay.StokAdedi = Convert.ToInt32(reader["StokAdedi"]);
                detay.UrunTuru = reader["UrunTuru"].ToString();

                // İŞTE YILDIZ BURADA: Artık KategoriId (rakam) değil, KategoriAdi (yazı) alıyoruz
                detay.KategoriAdi = reader["KategoriAdi"].ToString();

                // 3. Dolu kutuyu listeye ekle
                urundetaylar.Add(detay);
            }

            // 4. Kapanış işlemleri (Bunu unutursan program hata verir)
            reader.Close();
            baglanti.Close();

            // 5. Listeyi fırlat
            return urundetaylar;
        
        }
    }
}
