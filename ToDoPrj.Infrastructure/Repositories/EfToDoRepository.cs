using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoPrj.Domain.Entities;
using ToDoPrj.Domain.Repositories;
using ToDoPrj.Infrastructure.Context;

namespace ToDoPrj.Infrastructure.Repositories
{
    public class EfToDoRepository : IToDoRepository
    {
        private readonly ToDoDbContext _context;
        public EfToDoRepository(ToDoDbContext context)
        {
            _context = context;
        }
        public async Task<List<ToDo>> GetAllAsync()
        {
            return await _context.ToDos.ToListAsync();
        }
        public async Task<ToDo?> GetByIdAsync(Guid id)
        {
            return await _context.ToDos.FindAsync(id);
        }
        public async Task AddAsync(ToDo todo)
        {
            await _context.ToDos.AddAsync(todo);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(ToDo todo)
        {
            _context.ToDos.Update(todo);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(ToDo todo)
        {
            _context.ToDos.Remove(todo);
            await _context.SaveChangesAsync();
        }
        public async Task MarkCompletedAsync(Guid id)
        {
            var todo = await GetByIdAsync(id);
            if (todo == null) throw new KeyNotFoundException("Todo not found");
            todo.MarkCompleted();
            await UpdateAsync(todo);
        }
        public async Task MarkNotCompletedAsync(Guid id)
        {
            var todo = await GetByIdAsync(id);
            if (todo == null) throw new KeyNotFoundException("Todo not found");
            todo.MarkNotCompleted();
            await UpdateAsync(todo);
        }
    }
}
