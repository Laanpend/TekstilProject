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
    public class DepartmanlarRepository : Repository<Departman>,IDepartmanlarRepository
    {
        public override string ListProcName => "sp_departman_listele";

        public override string AddProcName => "sp_departman_ekle";

        public override string UpdateProcName => "sp_departman_guncelle";

        public override string DeleteProcName => "sp_departman_sil";

        public DepartmanlarRepository(DatabaseContext context) : base(context)
        {
        }
    }
}
