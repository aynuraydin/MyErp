using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using global::MyErp.Entities.DbClass.MyErp.Entities.DbClass;
using System.Collections.Generic;

namespace MyErp.Entities.DbClass
{
    

public class Malzeme
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Birim { get; set; }
        public int MalzemeGrupId { get; set; } // Foreign key  
        public ICollection<ReceteBaslik> ReceteBasliklari { get; set; }
        public ICollection<ReceteDetay> ReceteDetaylari { get; set; }
        public MalzemeGrup MalzemeGrup { get; set; }

        // Constructor to initialize collections  
        public Malzeme()
        {
            ReceteBasliklari = new HashSet<ReceteBaslik>();
            ReceteDetaylari = new HashSet<ReceteDetay>();
        }
    }
}//malzeme grup ıd ekle
    //ölçü birimine bağla


