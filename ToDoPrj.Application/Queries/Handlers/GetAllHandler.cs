using MediatR;
using ToDoPrj.Application.DTOs;
using ToDoPrj.Domain.Repositories;

namespace ToDoPrj.Application.Queries.Handlers
{
    public class GetAllHandler : IRequestHandler<GetAllQuery, List<ToDoDto>>
    {
        private readonly IToDoRepository _repository;
        public GetAllHandler(IToDoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ToDoDto>> Handle(GetAllQuery query, CancellationToken cancellationToken)
        {
            var todos = await _repository.GetAllAsync();
            if (todos == null)
            {
                throw new KeyNotFoundException("Bulunamadı");
            }

            todos = query.SortBy?.ToLower() switch
            {
                "title" => query.Descending ? todos.OrderByDescending(t => t.Title).ToList() : todos.OrderBy(t => t.Title).ToList(),
                "created" or "createdat" => query.Descending ? todos.OrderByDescending(t => t.CreatedAt).ToList() : todos.OrderBy(t => t.CreatedAt).ToList(),
                "deadline" => query.Descending ? todos.OrderByDescending(t => t.Deadline).ToList() : todos.OrderBy(t => t.Deadline).ToList(),
                _ => todos
            };

            return todos.Select(todo => new ToDoDto
            {
                Id = todo.Id,
                Title = todo.Title,
                Description = todo.Description,
                IsCompleted = todo.IsCompleted,
                CreatedAt = todo.CreatedAt,
                UpdatedAt = todo.UpdatedAt,
                Deadline = todo.Deadline
            }).ToList();

        }

    }
}
