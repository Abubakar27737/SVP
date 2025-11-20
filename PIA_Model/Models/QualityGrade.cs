using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Models
{
    public class QualityGrade : BaseEntity
    {
        public int Id { get; set; }
        public string Quality { get; set; }
        public int CargoTypeId { get; set; }

        public CargoType CargoType { get; set; }
    }
}
