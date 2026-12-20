using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoPrj.Application.DTOs;

namespace ToDoPrj.Application.Commands;

public class CreateCommand : IRequest<ToDoDto>
{
    [Required(ErrorMessage = "Başlık boş olamaz")]
    [MaxLength(100, ErrorMessage = "Başlık en fazla 100 karakter olabilir")]
    public string Title { get; set; } = string.Empty;
  
    [MaxLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir")]
    public string? Description { get; set; }

    public DateTime Deadline { get; set; }

}
