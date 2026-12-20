using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoPrj.Application.DTOs;

namespace ToDoPrj.Application.Services;


public interface IToDoServices
{
    Task<IEnumerable<ToDoDto>> GetAllAsync();
    Task<ToDoDto?> GetByIdAsync(Guid id);
    Task<ToDoDto> CreateAsync(CreateToDoDto dto);
    Task<ToDoDto> UpdateAsync(UpdateToDoDto dto);
    Task<ToDoDto> DeleteAsync(Guid id);
    Task<ToDoDto> MarkCompletedAsync(Guid id);
    Task<ToDoDto> MarkNotCompletedAsync(Guid id);
}
