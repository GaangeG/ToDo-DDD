using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoPrj.Application.DTOs;

namespace ToDoPrj.Application.Commands
{
    public class NotCompletedCommand(Guid id) : IRequest<ToDoDto>
    {
        public Guid Id { get; set; } = id;
    }
}
