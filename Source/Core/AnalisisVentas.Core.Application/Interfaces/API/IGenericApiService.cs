using System.Collections.Generic;
using System.Threading.Tasks;

namespace AnalisisVentas.Core.Application.Interfaces.Services
{
    public interface IGenericApiService<T> where T : class
    {
        Task<List<T>> GetAllAsync(string endpoint);
        Task<T?> GetByIdAsync(string endpoint, int id);
        Task<T?> AddAsync(string endpoint, T entity);
        Task<T?> UpdateAsync(string endpoint, int id, T entity);
        Task<bool> DeleteAsync(string endpoint, int id);
    }
}
