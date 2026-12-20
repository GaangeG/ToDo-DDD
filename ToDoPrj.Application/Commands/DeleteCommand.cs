using MediatR;
using ToDoPrj.Application.DTOs;

namespace ToDoPrj.Application.Commands;

public class DeleteCommand : IRequest<ToDoDto>
{
    public Guid Id { get; set; }
}
