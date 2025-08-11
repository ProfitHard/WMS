using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WMS.Models
{
    public class InboundDocument
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Document Number")]
        public string DocumentNumber { get; set; }

        [Required]
        [Display(Name = "Document Date")]
        [DataType(DataType.Date)]
        public DateTime DocumentDate { get; set; }

        public List<InboundResource> InboundResources { get; set; } // Navigation property - Validation removed

        public bool IsCancelled { get; set; } // Add this line
    }
}