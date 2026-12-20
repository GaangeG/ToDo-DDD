using System.Net;
using ToDoPrj.Application.DTOs;
using ToDoPrj.WebMvc.Models;

namespace ToDoPrj.WebMvc.Services
{
    public class ToDoApiClient
    {
        private readonly HttpClient _httpClient;
        public ToDoApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task AddAsync(CreateViewModel model)
        {
            var response = await _httpClient.PostAsJsonAsync($"api/todo", model);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Ekleme başarısız");
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            var response = await _httpClient.DeleteAsync($"api/todo/{id}");
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Silme başarısız");
            }
        }

        public async Task CompleteAsync(Guid id)
        {
            var response = await _httpClient.PatchAsync($"api/todo/{id}/complete", null);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Tamamlama başarısız");
            }
        }

        public async Task NotCompleteAsync(Guid id)
        {
            var response = await _httpClient.PatchAsync($"api/todo/{id}/uncomplete", null);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Tamamlanmamış olarak işaretleme başarısız");
            }
        }

        public async Task<UpdateViewModel> GetUpdateViewModelAsync(Guid id)
        {
            var todo = await _httpClient.GetFromJsonAsync<ToDoDto>($"api/todo/{id}");
            if (todo == null)
            {
                throw new Exception("Todo bulunamadı");
            }
            return new UpdateViewModel
            {
                Id = todo.Id,
                Title = todo.Title,
                Description = todo.Description,
                Deadline = todo.Deadline,
                IsCompleted = todo.IsCompleted
            };
        }

        public async Task UpdateAsync(UpdateViewModel model)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/todo/{model.Id}", model);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Güncelleme başarısız");
            }
        }

        public async Task<List<ToDoDto>> GetAllAsync(string? sortBy = null, bool descending = false)
        {
            var url = "api/todo";
            if (!string.IsNullOrEmpty(sortBy))
            {
                url += $"?sortBy={Uri.EscapeDataString(sortBy)}&descending={descending}";
            }
            var todos = await _httpClient.GetFromJsonAsync<List<ToDoDto>>(url);
            return todos ?? new List<ToDoDto>();
        }


        public async Task<ToDoDto?> GetByIdAsync(Guid id)
        {
            var response = await _httpClient.GetAsync($"api/todo/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ToDoDto>();
        }

    }
}
