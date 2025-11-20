using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Models
{
    public class ActualCargoQuantity : BaseEntity
    {
        public int Id { get; set; }
        public int RFIDetailsId { get; set; }
        public decimal? CargoQuantity { get; set; }
        public string CargoName { get; set; }
        public string CargoType { get; set; }

        public RFIDetails RFIDetails { get; set; }
    }
}
