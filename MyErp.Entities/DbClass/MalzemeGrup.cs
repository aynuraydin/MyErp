using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace MyErp.Entities.DbClass
{
    public class MalzemeGrup
    {
        public override string ToString()
        {
            return GrupAdi; // ComboBox'ta görünsün diye
        }

       


        public int Id { get; set; }

        [MaxLength(50, ErrorMessage = "Grup adı en fazla 50 karakter olabilir.")]
        [Required(ErrorMessage = "Grup adı boş geçilemez.")]
        [Display(Name = "Malzeme Grup Adı")] // DevExpress form/grid üzerinde bu isimle gösterilecek
        public string GrupAdi { get; set; }

        public ICollection<Malzeme>? Malzemeler { get; set; }

        public MalzemeGrup()
        {
            Malzemeler = new HashSet<Malzeme>();
        }
    }
}


