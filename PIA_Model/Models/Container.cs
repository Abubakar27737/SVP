using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Models
{
    public class Container : BaseEntity
    {
        public int ID { get; set; }
        public string Number { get; set; }
        public int ContainerTypeID { get; set; }
        public int ShipmentID { get; set; }

        [Newtonsoft.Json.JsonIgnore]
        public ContainerType ContainerType { get; set; }
    }
}
