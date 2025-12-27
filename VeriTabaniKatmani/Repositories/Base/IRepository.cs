using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeriTabaniKatmani.Repositories.Base
{
    public interface IRepository<T>
    {
        List<T> ToList();
        T Add(T item);
        int Update(T item);
        int Delete(int id);
        int Delete(T item);
    }
}
