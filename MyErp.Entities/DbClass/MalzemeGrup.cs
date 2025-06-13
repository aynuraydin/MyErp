using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyErp.Entities.DbClass
{
    using System.Collections.Generic;

    namespace MyErp.Entities.DbClass
    {
        public class MalzemeGrup
        {
            public int Id { get; set; }
            public string GrupAdi { get; set; }

            public ICollection<Malzeme> Malzemeler { get; set; }

            public MalzemeGrup()
            {
                Malzemeler = new HashSet<Malzeme>();
            }
        }
    }

}

