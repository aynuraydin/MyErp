using global::MyErp.Entities.DbClass.MyErp.Entities.DbClass;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyErp.Entities.DbClass
{

public class Malzeme
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "Birim adı adı boş geçilemez.")]
        [MaxLength(50, ErrorMessage = "Birim adı en fazla 50 karakter olabilir.")]
        [DisplayName("Malzeme Adı")] // DevExpress form/grid üzerinde bu isimle gösterilecek
       
        public string Ad { get; set; }
        public int MalzemeGrupId { get; set; } // Foreign key  
        public MalzemeGrup MalzemeGrup { get; set; } // ulaşmak istediğimiz malzeme grubuna götürür.
        public int OlcuBirimiId { get; set; }                  // OlcuBirimi foreign key
        public OlcuBırımı OlcuBırımı { get; set; }             // Navigasyon (kg, lt vs.)
        public double stokMiktari { get; set; } // Malzemenin stok miktarını tutar
        public ICollection<ReceteBaslik> ReceteBasliklari { get; set; }
        public ICollection<ReceteDetay> ReceteDetaylari { get; set; }
       
        public Malzeme()
        {
            ReceteBasliklari = new HashSet<ReceteBaslik>();
            ReceteDetaylari = new HashSet<ReceteDetay>();
        }
    }
}
    

