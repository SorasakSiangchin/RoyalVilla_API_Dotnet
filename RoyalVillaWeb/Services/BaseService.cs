using RoyalVilla.DTO;
using RoyalVillaWeb.Models;
using RoyalVillaWeb.Services.IServices;
using System;
using System.Text.Json;

namespace RoyalVillaWeb.Services
{
    public class BaseService : IBaseService
    {
        public IHttpClientFactory _httpClient { get; set; }

        // JsonSerializerOptions = ตั้งค่าวิธีการ Deserialize JSON (แปลง JSON เป็น C# Object)
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            // หมายถึง: ตัวอักษรเล็ก/ใหญ่ไม่สำคัญ เมื่อแปลง JSON → Object
            PropertyNameCaseInsensitive = true,
        };

        public ApiResponse<object> ResponseModel { get; set; }
        public BaseService(IHttpClientFactory httpClient)
        {
            this.ResponseModel = new();
            _httpClient = httpClient;
        }

        // ? => ค่านี้อาจเป็น null ได้
        public async Task<T?> SendAsync<T>(ApiRequest apiRequest)
        {
            try
            {
                // "RoyalVillaAPI" = ชื่อของ Named HttpClient ที่ลงทะเบียนไว้ใน DI Container
                var client = _httpClient.CreateClient("RoyalVillaAPI");
                var message = new HttpRequestMessage
                {
                    // UriKind.Relative = บอก Uri constructor ว่า URL นี้เป็น "Relative" ไม่ใช่ "Absolute"
                    RequestUri = new Uri(apiRequest.Url , uriKind: UriKind.Relative) ,
                    Method = GetHttpMethod(apiRequest.ApiType),
                };

                if(apiRequest.Data != null)
                {
                    message.Content = JsonContent.Create(apiRequest.Data, options: JsonOptions);
                }

                var apiResponse = await client.SendAsync(message);

                return await apiResponse.Content.ReadFromJsonAsync<T>(JsonOptions);

            }
            catch (Exception ex) 
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                // default = ค่าเริ่มต้น (Default Value) ของ Type นั้น ๆ
                return default;
            }
        }

        private static HttpMethod GetHttpMethod (SD.ApiType apiType)
        {
            return apiType switch
            {
                SD.ApiType.POST => HttpMethod.Post ,
                SD.ApiType.PUT => HttpMethod.Put ,
                SD.ApiType.DELETE => HttpMethod.Delete ,
                _=> HttpMethod.Get
            };
        }
    }
}
