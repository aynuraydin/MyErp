using Microsoft.EntityFrameworkCore;
using MyErp.Entities.AppClass;
using MyErp.Entities.DbClass;
using MyErp.Entities.DbClass.MyErp.Entities.DbClass;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MyErp.Bll.Managers
{
    public class MalzemeGrupManager
    {
        public List<MalzemeGrup> GetAllMalzemeGruplari()
        {
            using (var context = new AppDbContext())
            {
                return context.malzemeGrups.AsNoTracking().ToList();
            }
        }

        public MalzemeGrup? GetMalzemeGrupById(int id)
        {
            using (var context = new AppDbContext())
            {
                return context.malzemeGrups.AsNoTracking().FirstOrDefault(x => x.Id == id);
            }
        }

        public ResultClass AddMalzemeGrup(MalzemeGrup grup)
        {
            ResultClass result = new ResultClass();

            if (grup == null)
            {
                result.Result = false;
                result.AddMessage("Malzeme grup bilgisi boş olamaz.");
                return result;
            }

            if (string.IsNullOrEmpty(grup.GrupAdi))
            {
                result.Result = false;
                result.AddMessage("Grup adı boş olamaz.");
                return result;
            }

            if (grup.GrupAdi.Length > 50)
            {
                result.Result = false;
                result.AddMessage("Grup adı 50 karakterden uzun olamaz.");
                return result;
            }

            using (var context = new AppDbContext())
            {
                context.malzemeGrups.Add(grup);
                result = context.SaveChanges();
                return result;
            }
        }

        public ResultClass UpdateMalzemeGrup(MalzemeGrup grup)
        {
            ResultClass result = new ResultClass();

            if (grup == null)
            {
                result.Result = false;
                result.AddMessage("Malzeme grup bilgisi boş olamaz.");
                return result;
            }

            if (string.IsNullOrEmpty(grup.GrupAdi))
            {
                result.Result = false;
                result.AddMessage("Grup adı boş olamaz.");
                return result;
            }

            using (var context = new AppDbContext())
            {
                MalzemeGrup? existing = context.malzemeGrups.FirstOrDefault(x => x.Id == grup.Id);

                if (existing == null)
                {
                    result.Result = false;
                    result.AddMessage("Güncellenecek malzeme grup bulunamadı.");
                    return result;
                }

                existing.GrupAdi = grup.GrupAdi;

                result = context.SaveChanges();
                return result;
            }
        }
    }
}
