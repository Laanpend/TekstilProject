using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VarlikKatmani;
using VeriTabaniKatmani.DbAcces;
using VeriTabaniKatmani.Repositories.Base;

namespace VeriTabaniKatmani.Repositories
{
    public class PersonellerRepository : Repository<Personel>,IPersonellerRepository
    {
        public override string ListProcName => "sp_personel_listele";

        public override string AddProcName => "sp_personel_ekle";

        public override string UpdateProcName => "sp_personel_guncelle";

        public override string DeleteProcName => "sp_personel_sil";

        public PersonellerRepository(DatabaseContext context) : base(context)
        {
        }
    }
}
