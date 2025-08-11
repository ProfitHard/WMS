using System.ComponentModel.DataAnnotations;
using WMS.Models;

namespace WMS.Models
{
    public class InboundResource
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ресурс обязателен.")]
        public int ResourceId { get; set; }

        [Required(ErrorMessage = "Единица измерения обязательна.")]
        public int UnitOfMeasureId { get; set; }

        [Required(ErrorMessage = "Количество обязательно.")]
        [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть больше нуля.")]
        public decimal Quantity { get; set; } // Assuming Quantity is a decimal

        public int InboundDocumentId { get; set; }

        public Resource Resource { get; set; }
        public UnitOfMeasure UnitOfMeasure { get; set; }
        public InboundDocument InboundDocument { get; set; }
    }
}