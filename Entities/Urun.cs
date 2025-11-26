using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniERP_Odev.Entities
{
    public abstract class Urun
    {
        public int UrunId { get; set; }
        public int KategoriId { get; set; }
        public string UrunAdi { get; set; }
        public decimal Fiyat { get; set; }
        public int StokAdedi { get; set; }


        public string UrunTuru { get; set; }

        public virtual decimal KdvliFiyatHesapla()
        {
            return Fiyat * 1.18m;
        }

    }
}
