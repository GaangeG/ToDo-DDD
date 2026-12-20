using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoPrj.Application.DTOs;

namespace ToDoPrj.Application.Queries;

public class GetAllQuery : IRequest<List<ToDoDto>>
{
    public string? SortBy { get; set; }
    public bool Descending { get; set; }
}



    




