using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Models
{
    public class Country : BaseEntity
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Code { get; set; }
    }
}
