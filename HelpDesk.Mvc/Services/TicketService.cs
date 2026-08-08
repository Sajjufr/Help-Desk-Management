using System.Net.Http.Json;
using HelpDesk.Api.Models;

namespace HelpDesk.Mvc.Services
{
    public class TicketService
    {
        private readonly HttpClient _httpClient;

        public TicketService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Ticket>> GetAllTicketsAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<List<Ticket>>("api/Ticket");
            return response ?? new List<Ticket>();
        }

        public async Task<Ticket?> GetTicketByIdAsync(int id)
        {
            var response = await _httpClient.GetFromJsonAsync<Ticket>($"api/Ticket/{id}");
            return response;
        }

        public async Task<bool> CreateTicketAsync(Ticket ticket)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Ticket", ticket);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateTicketAsync(int id, Ticket ticket)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Ticket/{id}", ticket);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteTicketAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Ticket/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<Ticket>> GetTicketsByStatusAsync(string status)
        {
            var response = await _httpClient.GetFromJsonAsync<List<Ticket>>($"api/Ticket/Status/{status}");
            return response ?? new List<Ticket>();
        }
    }
}
