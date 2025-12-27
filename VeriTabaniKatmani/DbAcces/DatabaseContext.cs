using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VarlikKatmani.Base;
namespace VeriTabaniKatmani.DbAcces
{
    public class DatabaseContext
    {
        private SqlConnection connection;

        public DatabaseContext()
        {
            connection = new SqlConnection(@"Data Source =(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\BerkayCelalEmirDB.mdf;Integrated Security = True");
        }

        private void OpenConnection()
        {
            if (connection != null && connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
        }

        public void CloseConnection() 
        {
            if (connection != null && connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }

        public SqlCommand CreateCommand(string procedureName)
        {
            SqlCommand cmd = new SqlCommand(procedureName, connection);
            cmd.CommandType = CommandType.StoredProcedure;

            return cmd;
        }

        public SqlCommand CreateCommand(string procedureName, SqlParameter[] parameters)
        {
            SqlCommand cmd = new SqlCommand(procedureName, connection);
            cmd.Parameters.AddRange(parameters);
            cmd.CommandType = CommandType.StoredProcedure;

            return cmd;
        }

        public List<T> ToList<T>(SqlCommand cmd) where T : IModel
        {
            List<T> items = new List<T>();
            OpenConnection();
            var reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    T item = (T)Activator.CreateInstance(typeof(T));
                    item.Read(reader);
                    items.Add(item);
                }
            }
            reader.Close();
            CloseConnection();

            return items;
        }

        public object ExecuteScalar(SqlCommand cmd)
        {
            OpenConnection();
            var scalarVal = cmd.ExecuteScalar();
            CloseConnection();

            return scalarVal;
        }

        public int ExeucteNonQuery(SqlCommand cmd)
        {
            OpenConnection();
            int rowCount = cmd.ExecuteNonQuery();
            CloseConnection();

            return rowCount;
        }
    }
}
