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
    public class UrunlerRepository : Repository<Urunler>,IUrunlerRepository
    {
        public override string ListProcName => "sp_Urunler_List";

        public override string AddProcName => "sp_urun_ekle";

        public override string UpdateProcName => "sp_urun_guncelle";

        public override string DeleteProcName => "sp_urun_sil";

        public UrunlerRepository(DatabaseContext context) : base(context)
        {
        }
    }
}
