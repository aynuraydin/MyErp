using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyErp.Entities.DbClass
{
    public class Title
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ünvan adı boş geçilemez.")]
        [MaxLength(50, ErrorMessage = "Ünvan adı en fazla 50 karakter olabilir.")]
        [DisplayName("Ünvan Adı")] // DevExpress form/grid üzerinde bu isimle gösterilecek
        public string Name { get; set; }


        public List<User> Users { get; set; }

    }
}
