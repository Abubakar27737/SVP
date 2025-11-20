using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Models
{
    public class Regulator : BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
    }
}
