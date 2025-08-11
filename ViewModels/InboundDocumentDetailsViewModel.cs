using Microsoft.AspNetCore.Mvc.Rendering;
using WMS.Models;

namespace WMS.ViewModels
{
    public class InboundDocumentDetailsViewModel
    {
        public InboundDocument InboundDocument { get; set; }
        public InboundResource InboundResource { get; set; }
        public SelectList Resources { get; set; }
        public SelectList UnitsOfMeasure { get; set; }
    }
}