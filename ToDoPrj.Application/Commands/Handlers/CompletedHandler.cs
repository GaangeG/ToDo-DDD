using MediatR;
using ToDoPrj.Application.DTOs;
using ToDoPrj.Domain.Repositories;

namespace ToDoPrj.Application.Commands.Handlers
{
    public class CompletedHandler : IRequestHandler<CompletedCommand, ToDoDto>
    {
        private readonly IToDoRepository _repo;
        public CompletedHandler(IToDoRepository repo)
        {
            _repo = repo;
        }
        public async Task<ToDoDto> Handle(CompletedCommand command, CancellationToken cancellationToken)
        {
            var todo = await _repo.GetByIdAsync(command.Id);
            if (todo == null)
            {
                throw new KeyNotFoundException("Bulunamadı");
            }
            todo.MarkCompleted(); 
            await _repo.UpdateAsync(todo);
            return new ToDoDto
            {
                Id = todo.Id,
                Title = todo.Title,
                Description = todo.Description,
                IsCompleted = todo.IsCompleted,
                CreatedAt = todo.CreatedAt,
                UpdatedAt = todo.UpdatedAt,
                Deadline = todo.Deadline
            };
        }
    }
}
