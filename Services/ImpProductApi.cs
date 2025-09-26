using System.Text.Json;
using Tienda.Models;
using Tienda.Models.Common;

namespace Tienda.Services
{
    public class ImpProductApi : IProductApi
    {
        private readonly HttpClient _http;
        private static readonly JsonSerializerOptions _json = new() { PropertyNameCaseInsensitive = true };

        // Configuro el HttpClient AQUÍ adentro, con baseUrl de appsettings.json
        public ImpProductApi(IHttpClientFactory factory, IConfiguration config)
        {
            _http = factory.CreateClient(nameof(ImpProductApi));

            var baseUrl = config.GetValue<string>("ApiBaseUrl")
                         ?? throw new InvalidOperationException("Falta ApiBaseUrl en appsettings.json (MVC).");

            if (!baseUrl.EndsWith("/")) baseUrl += "/";
            _http.BaseAddress = new Uri(baseUrl);         // ej. http://localhost:5088/api/Tienda/
            _http.Timeout = TimeSpan.FromSeconds(30);
        }

        // Helper: lee texto y lanza excepción si la API no respondió 2xx
        private static async Task<string> ReadOrThrow(HttpResponseMessage r)
        {
            var txt = await r.Content.ReadAsStringAsync();
            if (!r.IsSuccessStatusCode)
                throw new Exception(string.IsNullOrWhiteSpace(txt) ? r.ReasonPhrase : txt);
            return txt;
        }

        // Helper: intenta deserializar con o sin wrapper { data: ... }
        private static T? DeserializeMaybeWrapped<T>(string json)
        {
            // 1) intenta ApiResponse<T>
            try
            {
                var wrapped = JsonSerializer.Deserialize<ApiResponse<T>>(json, _json);
                if (wrapped is not null && wrapped.Data is not null)
                    return wrapped.Data;
            }
            catch { /* ignoramos y probamos directo */ }

            // 2) intenta directo
            return JsonSerializer.Deserialize<T>(json, _json);
        }

        public async Task<IEnumerable<Product>> ListAsync()
        {
         

            var r = await _http.GetAsync(string.Empty);
            r.EnsureSuccessStatusCode();

            var response = await r.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<Product>>>();
            return response?.Data ?? Enumerable.Empty<Product>();



        }


        public Task<Product> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
        public async Task<Product> CreateAsync(Product product)
        {
            var resp = await _http.PostAsJsonAsync(string.Empty, product, _json);
            var txt = await ReadOrThrow(resp);
            return DeserializeMaybeWrapped<Product>(txt);
 
        }

        public async Task<bool> UpdateAsync(int id, Product product)
        {
            var resp = await _http.PutAsJsonAsync($"{id}",product,_json);
            var txt = await ReadOrThrow(resp);
            return DeserializeMaybeWrapped<bool>(txt);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var resp = await _http.DeleteAsync($"{id}");
            var txt = await ReadOrThrow(resp); 
            return DeserializeMaybeWrapped<bool>(txt);
        }
    }
}
