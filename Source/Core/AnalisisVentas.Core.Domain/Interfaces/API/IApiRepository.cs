using System.Collections.Generic;
using System.Threading.Tasks;

namespace AnalisisVentas.Core.Domain.Interfaces.Api
{
    public interface IApiRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync(string endpoint);
        Task<T?> GetByIdAsync(string endpoint, int id);
        Task<T?> AddAsync(string endpoint, T entity);
        Task<T?> UpdateAsync(string endpoint, int id, T entity);
        Task<bool> DeleteAsync(string endpoint, int id);
    }
}
