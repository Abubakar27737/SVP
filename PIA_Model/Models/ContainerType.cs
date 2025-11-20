using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Models
{
    public class ContainerType : BaseEntity
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
