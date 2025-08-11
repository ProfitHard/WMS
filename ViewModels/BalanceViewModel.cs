using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WMS.ViewModels
{
    public class BalanceViewModel
    {
        public string ResourceName { get; set; }
        public string UnitOfMeasureName { get; set; }
        public decimal Quantity { get; set; }
    }
}