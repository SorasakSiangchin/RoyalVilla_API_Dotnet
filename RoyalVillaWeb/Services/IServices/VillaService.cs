using RoyalVilla.DTO;
using RoyalVillaWeb.Models;

namespace RoyalVillaWeb.Services.IServices
{
    public class VillaService : BaseService , IVillaService
    {

        private const string APIEndpoint = "/api/villa";
        public VillaService(IHttpClientFactory httpClient , IConfiguration configuration) : base(httpClient)
        {
        }

        public async Task<T?> CreateAsync<T>(VillaCreateDTO dto, string token)
        {
            return await SendAsync<T>(new ApiRequest
            {
                ApiType = SD.ApiType.POST ,
                Data = dto ,
                Url = APIEndpoint,
                Token = token
            });
        }

        public async Task<T?> DeleteAsync<T>(int id, string token)
        {
            return await SendAsync<T>(new ApiRequest
            {
                ApiType = SD.ApiType.DELETE,
                Url = $"{APIEndpoint}/{id}",
                Token = token
            });
        }

        public async Task<T?> GetAllAsync<T>(string token)
        {
            return await SendAsync<T>(new ApiRequest
            {
                ApiType = SD.ApiType.GET,
                Url = APIEndpoint,
                Token = token
            });
        }

        public async Task<T?> GetAsync<T>(int id, string token)
        {
            return await SendAsync<T>(new ApiRequest
            {
                ApiType = SD.ApiType.GET,
                Url = $"{APIEndpoint}/{id}",
                Token = token
            });
        }

        public async Task<T?> UpdateAsync<T>(VillaUpdateDTO dto, string token)
        {
            return await SendAsync<T>(new ApiRequest
            {
                ApiType = SD.ApiType.PUT,
                Data = dto ,
                Url = $"{APIEndpoint}/{dto.Id}",
                Token = token
            });
        }
    }
}
