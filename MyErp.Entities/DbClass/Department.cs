using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;

namespace MyErp.Entities.DbClass
{
    public class Department
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Departman adı boş geçilemez.")]
        [MaxLength(50, ErrorMessage = "Departman adı en fazla 50 karakter olabilir.")]
        [DisplayName("Departman Adı")] // DevExpress form/grid üzerinde bu isimle gösterilecek
        public string Name { get; set; }



        public List<User> Users { get; set; } 

    }
}


