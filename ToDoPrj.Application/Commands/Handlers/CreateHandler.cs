using MediatR;
using ToDoPrj.Application.DTOs;
using ToDoPrj.Domain.Entities;
using ToDoPrj.Domain.Repositories;


namespace ToDoPrj.Application.Commands.Handlers;

public class CreateHandler : IRequestHandler<CreateCommand, ToDoDto>
{
    private readonly IToDoRepository _repo;
    public CreateHandler(IToDoRepository repo) {_repo = repo;}

    public async Task<ToDoDto> Handle(CreateCommand command, CancellationToken cancellationToken)
    {
        var todo = new ToDo(command.Title, command.Description, command.Deadline);
        await _repo.AddAsync(todo);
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
