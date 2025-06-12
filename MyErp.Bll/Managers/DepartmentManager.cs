using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyErp.Bll.Managers
{
    public class DepartmentManager
    {
        public List<Entities.DbClass.Department> GetAllDepartments()
        {
            using (var context = new Entities.DbClass.AppDbContext())
            {
                return context.Departments.AsNoTracking().ToList();
            }
        }
    }
}
