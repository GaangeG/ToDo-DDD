using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ToDoPrj.WebMvc.Models;
using ToDoPrj.WebMvc.Services;

namespace ToDoPrj.WebMvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly ToDoApiClient _apiClient;

        public HomeController(ToDoApiClient apiClient)
        {
            _apiClient = apiClient;
        }
        public async Task<IActionResult> Index(string? sortBy, bool descending = false)
        {
            var todos = await _apiClient.GetAllAsync(sortBy, descending);
            return View(todos);
        }

        public async Task<IActionResult> Completed()
        {
            var todo = await _apiClient.GetAllAsync();
            var completedToDo = todo.Where(t => t.IsCompleted).ToList();
            return View("Index", completedToDo);
        }

        public async Task<IActionResult> NotCompleted()
        {
            var todos = await _apiClient.GetAllAsync();
            var notCompletedToDo = todos.Where(t => !t.IsCompleted).ToList();
            return View("Index", notCompletedToDo);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Update(Guid id)
        {
            var todo = await _apiClient.GetByIdAsync(id);
            if (todo == null)
            {
                return NotFound();
            }
            var viewModel = new UpdateViewModel
            {
                Id = todo.Id,
                Title = todo.Title,
                Description = todo.Description,
                Deadline = todo.Deadline,
                IsCompleted = todo.IsCompleted
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _apiClient.AddAsync(model);
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _apiClient.UpdateAsync(model);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _apiClient.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Complete(Guid id)
        {
            try
            {
                await _apiClient.CompleteAsync(id);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> NotComplete(Guid id)
        {
            try
            {
                await _apiClient.NotCompleteAsync(id);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index");
        }
    }
}
