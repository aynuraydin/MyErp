using Microsoft.EntityFrameworkCore.Query.Internal;
using MyErp.Entities.DbClass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyErp.Entities.DbClass
{
    public class User
    {
        public int Id { get; set; }


        public int DepartmentId { get; set; }
        public int TitleId { get; set; }


        public Department Department { get; set; }
        public Title Title { get; set; }


        [Required(ErrorMessage = "Ad boş geçilemez.")]
        [MaxLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Soyad boş geçilemez.")]
        [MaxLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "E-posta boş geçilemez.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [MaxLength(100, ErrorMessage = "E-posta en fazla 100 karakter olabilir.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Şifre boş geçilemez.")]
        [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalı.")]
        [MaxLength(50, ErrorMessage = "Şifre en fazla 50 karakter olabilir.")]
        public string Password { get; set; } = null!;

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";

    }
}
