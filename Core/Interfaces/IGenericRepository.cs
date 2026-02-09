using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<T?> GetByIdAsync(int Id);
        Task<IReadOnlyList<T>> GetListAsync();
        void Add(T item);
        void Update(T item);
        void Delete(T item);
        Task<bool> SaveAllAsync();
        bool Exists(int id);
    }
}
