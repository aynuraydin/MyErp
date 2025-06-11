using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyErp.Entities.DbClass
{
    public class Role
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Rol adı boş geçilemez.")]
        [MaxLength(50, ErrorMessage = "Rol adı en fazla 50 karakter olabilir.")]
        [DisplayName("Rol Adı")] // DevExpress form/grid üzerinde bu isimle gösterilecek
        public string Name { get; set; }
    }
}
