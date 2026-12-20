using MediatR;
using System.ComponentModel.DataAnnotations;
using ToDoPrj.Application.DTOs;

namespace ToDoPrj.Application.Commands;

public class UpdateCommand : IRequest<ToDoDto>
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Başlık boş olamaz")]
    [MaxLength(100, ErrorMessage = "Başlık en fazla 100 karakter olabilir")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir")]
    public string? Description { get; set; }

    public bool IsCompleted { get; set; }
    public DateTime Deadline { get; set; }
}
