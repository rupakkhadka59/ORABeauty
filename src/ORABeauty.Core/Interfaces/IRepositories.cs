using System.Collections.Generic;

namespace ORABeauty.Core.Interfaces
{
    public interface IRepository<T>
    {
        IEnumerable<T> GetAll();
        T GetById(int id);
        T Add(T entity);
    }
}
