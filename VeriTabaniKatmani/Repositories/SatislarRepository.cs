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
    public class SatislarRepository:Repository<Satislar>,ISatislarRepository
    {
        public override string ListProcName => "sp_satis_listele";

        public override string AddProcName => "sp_satis_ekle";

        public override string UpdateProcName => "";

        public override string DeleteProcName => "";

        public SatislarRepository(DatabaseContext context) : base(context)
        {
        }
    }
}
