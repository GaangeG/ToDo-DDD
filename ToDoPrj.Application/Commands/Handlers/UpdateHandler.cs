using MediatR;
using ToDoPrj.Application.DTOs;
using ToDoPrj.Domain.Repositories;

namespace ToDoPrj.Application.Commands.Handlers;

public class UpdateHandler : IRequestHandler<UpdateCommand, ToDoDto>
{
    private readonly IToDoRepository _repo;
    public UpdateHandler(IToDoRepository repo) { _repo = repo;}
    public async Task<ToDoDto> Handle(UpdateCommand command, CancellationToken cancellationToken)
    {
        var todo = await _repo.GetByIdAsync(command.Id);
        if (todo == null)
        {
            throw new KeyNotFoundException("Bulunamadı");
        }
        todo.Update(command.Title, command.Description,command.IsCompleted,command.Deadline);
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
