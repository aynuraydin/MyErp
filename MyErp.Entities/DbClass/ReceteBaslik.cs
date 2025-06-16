using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace MyErp.Entities.DbClass
{
    
    public class ReceteBaslik
    {
        public int Id { get; set; }

        public int MalzemeId { get; set; }
        public Malzeme Malzeme { get; set; }

        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }
        public bool Aktif { get; set; }

        public ICollection<ReceteDetay> ReceteDetaylari { get; set; }//bir ret-çetenin birden fazla detayı olabilir.
    }
}    //Icollection birden fazla ilişki olduğunu göstermek için kullanılır.

