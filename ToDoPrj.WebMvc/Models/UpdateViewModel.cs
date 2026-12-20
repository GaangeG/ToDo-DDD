using System.ComponentModel.DataAnnotations;

namespace ToDoPrj.WebMvc.Models
{
    public class UpdateViewModel
    {
        public Guid Id { get; set; }
        
        [Required(ErrorMessage = "Başlık boş olamaz")]
        [MaxLength(100, ErrorMessage = "Başlık en fazla 100 karakter olabilir")]
        public string Title { get; set; } = string.Empty;
        
        [MaxLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir")]
        public string? Description { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Tarih boş olamaz")]
        [DataType(DataType.DateTime, ErrorMessage = "Geçerli bir tarih girin")]
        public DateTime Deadline { get; set; }

        public bool IsCompleted { get; set; } = false;

    }
}
