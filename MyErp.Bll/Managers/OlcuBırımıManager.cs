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
    public class OlcuBırımıManager
    {
        public List<OlcuBırımı> GetAllOlcuBirimleri()
        {
            using (var context = new AppDbContext())
            {
                return context.OlcuBirimleri.ToList();
            }
        }
    }
}
