using System.ComponentModel.DataAnnotations;

namespace WMS.Models
{
    public class Resource
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Наименование обязательно.")]
        [MaxLength(255, ErrorMessage = "Наименование не может быть длиннее 255 символов.")]
        public string Name { get; set; }

        public bool IsArchived { get; set; } = false;

        public Resource()
        {
            Name = string.Empty;
        }
    }
}