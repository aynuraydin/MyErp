using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyErp.Entities.DbClass
{
    public class OlcuBırımı
    {
        public int Id { get; set; }//Benzersiz ıd değerini tutar.
        public override string ToString()
        {
            return BirimAdi; // ComboBox'ta görünmesini istediğimiz alan
        }



        [Required(ErrorMessage = "Kod adı adı boş geçilemez.")]
        [MaxLength(50, ErrorMessage = "Kod adı en fazla 50 karakter olabilir.")]
        [DisplayName("Kod Adı")] // DevExpress form/grid üzerinde bu isimle gösterilecek
        public string kod { get; set; }

        [Required(ErrorMessage = "Birim adı adı boş geçilemez.")]
        [MaxLength(50, ErrorMessage = "Birim adı en fazla 50 karakter olabilir.")]
        [DisplayName("Birim Adı")] // DevExpress form/grid üzerinde bu isimle gösterilecek
        public string BirimAdi { get; set; } // Örnek: "Kilogram", "Litre", "Adet" vb.
        public ICollection<ReceteDetay> ReceteDetaylari { get; set; }  // Bu ölçü birimi ile ilişkili reçete detayları
        public ICollection<Malzeme> Malzemeler { get; set; }
        public  OlcuBırımı()
        {
            ReceteDetaylari = new HashSet<ReceteDetay>();
        }
        

        //birim adı zorunlu olmalı
    }
}
