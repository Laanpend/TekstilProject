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
    public class KategorilerRepository : Repository<Kategoriler>,IKategorilerRepository
    {
        public override string ListProcName => "sp_kategori_listele";

        public override string AddProcName => "sp_kategori_ekle";

        public override string UpdateProcName => "sp_kategori_guncelle";

        public override string DeleteProcName => "sp_kategori_sil";

        public KategorilerRepository(DatabaseContext context) : base(context)
        {
        }
    }
}
