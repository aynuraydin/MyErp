using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyErp.Entities.DbClass
{
    public class ReceteDetay
    {
        public int Id { get; set; }

        public int ReceteBaslikId { get; set; }
        public ReceteBaslik ReceteBaslik { get; set; }

        public int KullanilanMalzemeId { get; set; }
        public Malzeme KullanilanMalzeme { get; set; }

        public decimal Miktar { get; set; }
       
        public int OlcuBirimiId { get; set; }  // Ölçü birimi foreign key
        public OlcuBırımı OlcuBırımı { get; set; }  // Navigasyon özelliği
    }

}
