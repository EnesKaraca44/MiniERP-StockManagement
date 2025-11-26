using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniERP_Odev.Entities;

namespace MiniERP_Odev.DataAccess
{
    internal class KategoriDal
    {

        SqlConnection baglanti = new SqlConnection(@"Server=DESKTOP-481QPK8\SQLEXPRESS; Database=MiniERP_Db; Integrated Security=True;");
         
        public List<Kategori> GetAll()
        {
            if(baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
            }

            SqlCommand komut = new SqlCommand("Select * from Kategoriler", baglanti);
            SqlDataReader reader =komut.ExecuteReader();
            List<Kategori> kategoriler =new List<Kategori>();
            while (reader.Read())
            {
                Kategori kategori = new Kategori()
                {
                    KategoriId = Convert.ToInt32(reader["KategoriId"]),
                    KategoriAdi = reader["KategoriAdi"].ToString(),
                    Aciklama = reader["Aciklama"].ToString()
                };
                kategoriler.Add(kategori);

            }
            reader.Close();
            baglanti.Close();
            return kategoriler;

        }
        public void Add(Kategori kategori)
        {
            if(baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
            }
            SqlCommand komut = new SqlCommand("Insert into Kategoriler (KategoriAdi,Aciklama) values (@kategoriAdi ,@aciklama)", baglanti);

            komut.Parameters.AddWithValue("@kategoriAdi", kategori.KategoriAdi);
            komut.Parameters.AddWithValue("@aciklama",kategori.Aciklama);
            komut.ExecuteNonQuery();
            baglanti.Close();

        }

        public void Update(Kategori kategori)
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
            }
            SqlCommand komut = new SqlCommand("Update Kategoriler set KategoriAdi =@kategoriAdi,Aciklama =@aciklama where KategoriId=@kategoriId ", baglanti);
            komut.Parameters.AddWithValue("@kategoriAdi", kategori.KategoriAdi);
            komut.Parameters.AddWithValue("@aciklama", kategori.Aciklama);
            komut.Parameters.AddWithValue("@kategoriId", kategori.KategoriId);
            komut.ExecuteNonQuery();
            baglanti.Close();

        }
        public void Delete(Kategori kategori)
        {
            if (baglanti.State == ConnectionState.Closed)
            {
                baglanti.Open();
            }
            SqlCommand komut = new SqlCommand("Delete from Kategoriler where KategoriId=@kategoriId ", baglanti);
            komut.Parameters.AddWithValue("@kategoriId", kategori.KategoriId);
            komut.ExecuteNonQuery();
            baglanti.Close();

        }


    }
}
