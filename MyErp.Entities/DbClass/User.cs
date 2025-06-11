using MyErp.Entities.DbClass;
using System;
using System.Collections.Generic;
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
    }
}
