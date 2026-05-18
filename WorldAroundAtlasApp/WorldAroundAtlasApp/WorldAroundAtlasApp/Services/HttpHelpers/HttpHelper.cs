using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace WorldAroundAtlasApp.Services.HttpHelpers
{
    public static class HttpHelper
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        // Настройки сериализации (регистронезависимость и т.д.)
        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        /// <summary>
        /// Универсальный GET запрос
        /// </summary>
        public static async Task<T> GetAsync<T>(string url)
        {
            try
            {
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string jsonResponse = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<T>(jsonResponse, _jsonOptions);
            }
            catch (Exception ex)
            {
                // Здесь можно добавить логирование
                throw new Exception($"Ошибка при выполнении GET: {ex.Message}");
            }
        }

        /// <summary>
        /// Универсальный POST запрос
        /// </summary>
        public static async Task<TResponse> PostAsync<TRequest, TResponse>(string url, TRequest data)
        {
            try
            {
                // Сериализуем объект в JSON
                string jsonContent = JsonSerializer.Serialize(data, _jsonOptions);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(url, content);
                response.EnsureSuccessStatusCode();

                string jsonResponse = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<TResponse>(jsonResponse, _jsonOptions);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при выполнении POST: {ex.Message}");
            }
        }
    }
}
