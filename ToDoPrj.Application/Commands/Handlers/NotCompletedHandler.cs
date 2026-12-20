using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoPrj.Application.DTOs;
using ToDoPrj.Domain.Repositories;

namespace ToDoPrj.Application.Commands.Handlers
{
    public class NotCompletedHandler : IRequestHandler<NotCompletedCommand, ToDoDto>
    {
        private readonly IToDoRepository _repo;
        public NotCompletedHandler(IToDoRepository repo)
        {
            _repo = repo;
        }
        public async Task<ToDoDto> Handle(NotCompletedCommand command, CancellationToken cancellationToken)
        {
            var todo = await _repo.GetByIdAsync(command.Id);
            if (todo == null)
            {
                throw new KeyNotFoundException("Bulunamadı");
            }
            todo.MarkNotCompleted();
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
