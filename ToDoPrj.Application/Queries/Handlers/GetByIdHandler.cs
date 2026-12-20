using MediatR;
using ToDoPrj.Application.DTOs;
using ToDoPrj.Domain.Repositories;

namespace ToDoPrj.Application.Queries.Handlers;

public class GetByIdHandler : IRequestHandler<GetByIdQuery, ToDoDto>
{
    private readonly IToDoRepository _repo;
    public GetByIdHandler(IToDoRepository repo) {_repo = repo;}

    public async Task<ToDoDto> Handle(GetByIdQuery query, CancellationToken cancellationToken)
    {
        var todo = await _repo.GetByIdAsync(query.Id);
        if (todo == null)
        {
            throw new KeyNotFoundException("Bulunamadı");
        }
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
