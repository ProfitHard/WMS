using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using WMS.Models;

namespace WMS.ViewModels
{
    public class InboundDocumentCreateViewModel
    {
        public InboundDocument InboundDocument { get; set; }

        [Required(ErrorMessage = "Resource is required")]
        public int ResourceId { get; set; }

        [Required(ErrorMessage = "Unit of Measure is required")]
        public int UnitOfMeasureId { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public decimal Quantity { get; set; }

        public List<SelectListItem> Resources { get; set; } // Validation removed
        public List<SelectListItem> UnitsOfMeasure { get; set; } // Validation removed
    }
}