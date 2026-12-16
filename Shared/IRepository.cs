using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public interface IRepository<T> where T : class, IDomainObject, new()
    {
        void Create(T obj);
        IEnumerable<T> ReadAll();
        T ReadById(int id);
        void Update(T obj);
        void Delete(T obj);
    }
}