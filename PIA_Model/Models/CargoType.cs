using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Models
{
    public class CargoType : BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string HsCode { get; set; }
        public string Description { get; set; }
        public string PIAType { get; set; }
    }
}
