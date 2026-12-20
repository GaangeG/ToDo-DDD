using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoPrj.Application.DTOs;

namespace ToDoPrj.Application.Queries;

public class GetByIdQuery : IRequest<ToDoDto>
{
    public GetByIdQuery(Guid id)
    {
        Id = id;
    }

    public Guid Id { get; set; }
    
}
