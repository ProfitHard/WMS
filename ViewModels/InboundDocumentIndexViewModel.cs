using Microsoft.AspNetCore.Mvc.Rendering;
using WMS.Models;

namespace WMS.ViewModels
{
    public class InboundDocumentIndexViewModel
    {
        public List<InboundDocument> InboundDocuments { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<string> DocumentNumbers { get; set; }
        public List<int> ResourceIds { get; set; }
        public List<int> UnitOfMeasureIds { get; set; }

        public MultiSelectList Resources { get; set; }
        public MultiSelectList UnitsOfMeasure { get; set; }
        public MultiSelectList DocumentNumberList { get; set; }
    }
}
