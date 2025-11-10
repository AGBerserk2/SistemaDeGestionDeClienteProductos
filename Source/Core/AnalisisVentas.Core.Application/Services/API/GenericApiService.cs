using AnalisisVentas.Core.Application.Interfaces.Services;
using AnalisisVentas.Core.Domain.Interfaces.Api;

namespace AnalisisVentas.Core.Application.Services.Api
{
    public class GenericApiService<T> : IGenericApiService<T> where T : class
    {
        private readonly IApiRepository<T> _repository;

        public GenericApiService(IApiRepository<T> repository)
        {
            _repository = repository;
        }

        public Task<List<T>> GetAllAsync(string endpoint) => _repository.GetAllAsync(endpoint);
        public Task<T?> GetByIdAsync(string endpoint, int id) => _repository.GetByIdAsync(endpoint, id);
        public Task<T?> AddAsync(string endpoint, T entity) => _repository.AddAsync(endpoint, entity);
        public Task<T?> UpdateAsync(string endpoint, int id, T entity) => _repository.UpdateAsync(endpoint, id, entity);
        public Task<bool> DeleteAsync(string endpoint, int id) => _repository.DeleteAsync(endpoint, id);
    }
}
