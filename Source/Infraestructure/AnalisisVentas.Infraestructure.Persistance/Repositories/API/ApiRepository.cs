using AnalisisVentas.Core.Domain.Interfaces.Api;
using System.Net.Http;
using System.Net.Http.Json;

namespace AnalisisVentas.Infrastructure.Persistence.Repositories.Api
{
    public class ApiRepository<T> : IApiRepository<T> where T : class
    {
        private readonly HttpClient _httpClient;

        public ApiRepository(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<T>> GetAllAsync(string endpoint)
        {
            return await _httpClient.GetFromJsonAsync<List<T>>(endpoint) ?? new List<T>();
        }

        public async Task<T?> GetByIdAsync(string endpoint, int id)
        {
            return await _httpClient.GetFromJsonAsync<T>($"{endpoint}/{id}");
        }

        public async Task<T?> AddAsync(string endpoint, T entity)
        {
            var response = await _httpClient.PostAsJsonAsync(endpoint, entity);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task<T?> UpdateAsync(string endpoint, int id, T entity)
        {
            var response = await _httpClient.PutAsJsonAsync($"{endpoint}/{id}", entity);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task<bool> DeleteAsync(string endpoint, int id)
        {
            var response = await _httpClient.DeleteAsync($"{endpoint}/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
