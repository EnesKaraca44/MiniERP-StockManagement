using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniERP_Odev.Entities
{
    public class UrunDetay
    {
        public int UrunId { get; set; }
        public string UrunAdi { get; set; }
        public decimal Fiyat {  get; set; }
        public int StokAdedi {  get; set; }
        public string UrunTuru { get; set; }
        public string KategoriAdi { get; set; }
    }
}
