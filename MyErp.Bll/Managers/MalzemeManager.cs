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
    public class MalzemeManager
    {
        public List<Malzeme> GetAllMalzemes()
        {
            using (var context = new AppDbContext())
            {
                // Fix: Correct the property name to match the DbSet defined in AppDbContext  
                return context.MaLzemes.Include(m => m.MalzemeGrup).Include(m => m.OlcuBırımı).AsNoTracking().ToList();
            }
        }

        public Malzeme GetMalzemeById(int id)
        {
            using (var context = new AppDbContext())
            {
                // Fix: Correct the property name to match the DbSet defined in AppDbContext  
                return context.MaLzemes.AsNoTracking().FirstOrDefault(m => m.Id == id);
            }
        }

        public ResultClass AddMalzeme(Malzeme malzeme)
        {
            ResultClass result = new ResultClass();
            if (malzeme == null)
            {
                result.Result = false;
                result.AddMessage("Malzeme bilgisi boş olamaz.");
                return result;
            }
            // Fix: Correct the property name from 'Name' to 'Ad' to match the Malzeme class definition  
            if (string.IsNullOrEmpty(malzeme.Ad))
            {
                result.Result = false;
                result.AddMessage("Malzeme adı boş olamaz.");
                return result;
            }
            if (malzeme.Ad.Length > 50)
            {
                result.Result = false;
                result.AddMessage("Malzeme adı 50 karakterden uzun olamaz.");
                return result;
            }
            using (var context = new AppDbContext())
            {
                context.MaLzemes.Add(malzeme);
                result = context.SaveChanges();
                return result;
            }
        }
        public ResultClass UpdateMalzeme(Malzeme malzeme)
        {
            ResultClass result = new ResultClass();
            if (malzeme == null)
            {
                result.Result = false;
                result.AddMessage("Malzeme bilgisi boş olamaz.");
                return result;
            }
            // Fix: Correct the property name from 'Name' to 'Ad' to match the Malzeme class definition  
            if (string.IsNullOrEmpty(malzeme.Ad))
            {
                result.Result = false;
                result.AddMessage("Malzeme adı boş olamaz.");
                return result;
            }
            if (malzeme.Ad.Length > 50)
            {
                result.Result = false;
                result.AddMessage("Malzeme adı 50 karakterden uzun olamaz.");
                return result;
            }
            using (var context = new AppDbContext())
            {
                context.MaLzemes.Update(malzeme);
                result = context.SaveChanges();
                return result;
            }
        }
    }
}