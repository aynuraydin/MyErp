using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyErp.Entities.DbClass;
using MyErp.Entities.AppClass;

namespace MyErp.Bll.Managers
{
    public class DepartmentManager
    {
        public List<Department> GetAllDepartments()
        {
            using (var context = new AppDbContext())
            {
                return context.Departments.AsNoTracking().ToList();
            }
        }

        public Department GetDepartmentById(int id)
        {
            using (var context = new AppDbContext())
            {
                return context.Departments.AsNoTracking().FirstOrDefault(d => d.Id == id);
            }
        }

        public ResultClass AddDepartment(Department department)
        {
            ResultClass result = new ResultClass();
            if (department == null)
            {
                result.Result = false;
                result.AddMessage("Departman bilgisi boş olamaz.");
                return result;
            }

            if (string.IsNullOrEmpty(department.Name))
            {
                result.Result = false;
                result.AddMessage("Departman adı boş olamaz.");
                return result;
            }

            if (department.Name.Length > 50)
            {
                result.Result = false;
                result.AddMessage("Departman adı 50 karakterden uzun olamaz.");
                return result;
            }

            using (var context = new AppDbContext())
            {
                context.Departments.Add(department);
                result = context.SaveChanges();
                return result;
            }
        }

        public ResultClass UpdateDepartment(Department department)
        {
            ResultClass result = new ResultClass();
            if (department == null)
            {
                result.Result = false;
                result.AddMessage("Departman bilgisi boş olamaz.");
                return result;
            }

            if (string.IsNullOrEmpty(department.Name))
            {
                result.Result = false;
                result.AddMessage("Departman adı boş olamaz.");
                return result;
            }

            if (department.Name.Length > 50)
            {
                result.Result = false;
                result.AddMessage("Departman adı 50 karakterden uzun olamaz.");
                return result;
            }

            using (var context = new AppDbContext())
            {
                Department existingDepartment = context.Departments.FirstOrDefault(d => d.Id == department.Id);

                if (existingDepartment == null)
                {
                    result.Result = false;
                    result.AddMessage("Güncellenecek departman bulunamadı.");
                    return result;
                }

                existingDepartment.Name = department.Name;
                result = context.SaveChanges();
                return result;
            }
        }
    }
}
