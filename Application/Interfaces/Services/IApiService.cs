
using Application.Services.Models;

namespace Application.Interfaces.Services
{
    public interface IApiService
    {
        Task<ApiResponse<T>> GetAsync<T>(string endpoint);

        Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(string endpoint, TRequest data);

        Task<ApiResponse<TResponse>> PutAsync<TRequest, TResponse>(string endpoint, TRequest data);

        Task<ApiResponse<TResponse>> DeleteAsync<TResponse>(string endpoint);
    }
}
