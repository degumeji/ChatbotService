using System.Net.Http.Json;
using ChatbotService.Models;

namespace ChatbotService.Services
{
    public interface IExternalApiService
    {
        Task<string> GetTicketStatus(string id);
        Task<string> CreateTicket(TicketData data);
    }

    public class ExternalApiService : IExternalApiService
    {
        private readonly HttpClient _httpClient;
        private string? _cachedToken;

        public ExternalApiService(HttpClient httpClient) => _httpClient = httpClient;

        private async Task EnsureToken()
        {
            if (string.IsNullOrEmpty(_cachedToken))
            {
                var response = await _httpClient.PostAsJsonAsync("api-mock/oauth/token", new { client_id = "bot_user" });
                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception("Error obteniendo token");
                }
                var result = await response.Content.ReadFromJsonAsync<TokenResponse>();
                _cachedToken = result?.access_token ?? string.Empty;
            }
        }

        public async Task<string> CreateTicket(TicketData data)
        {
            await EnsureToken();
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _cachedToken);
            var res = await _httpClient.PostAsJsonAsync("api-mock/tickets", data);
            if (!res.IsSuccessStatusCode)
            {
                throw new Exception("Error creando ticket");
            }
            var result = await res.Content.ReadFromJsonAsync<TicketResponse>();
            return result?.id ?? "";
        }

        public async Task<string> GetTicketStatus(string id)
        {
            await EnsureToken();
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _cachedToken);
            var res = await _httpClient.GetAsync($"api-mock/tickets/{id}");

            if (res.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                _cachedToken = null; // Forzar renovación
                return await GetTicketStatus(id);
            }
            return await res.Content.ReadAsStringAsync();
        }
    }
}