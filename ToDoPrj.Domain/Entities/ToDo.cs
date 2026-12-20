using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoPrj.Domain.Entities;


  public class ToDo
{
    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public string? Description { get; private set; }
    public bool IsCompleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public DateTime Deadline { get; set; }

    public ToDo(string title, string? description, DateTime deadline)
    {
        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        Deadline = deadline;
        IsCompleted = false;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkCompleted()
    {
        IsCompleted = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkNotCompleted()
    {
        IsCompleted = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Update(string title, string? description, bool isCompleted, DateTime deadline)
    {
        Title = title;
        Description = description;
        IsCompleted = isCompleted;
        Deadline = deadline;
        UpdatedAt = DateTime.UtcNow;
    }

}