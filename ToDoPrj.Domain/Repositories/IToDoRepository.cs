using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ToDoPrj.Domain.Entities;

namespace ToDoPrj.Domain.Repositories;

public interface IToDoRepository
{
    Task<List<ToDo>> GetAllAsync();
    Task<ToDo?> GetByIdAsync(Guid id);
    Task AddAsync (ToDo todo);
    Task UpdateAsync (ToDo todo);
    Task DeleteAsync (ToDo todo);
    Task MarkCompletedAsync(Guid id);
    Task MarkNotCompletedAsync(Guid id);

}
