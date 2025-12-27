using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VarlikKatmani.Base
{
    public interface IModel
    {   
        int Id { get; set; }
        

        void Read(SqlDataReader reader);
        SqlParameter[] GetInsertParameters();
        SqlParameter[] GetUpdateParameters();
        SqlParameter[] GetDeleteParameters();
    }
}
