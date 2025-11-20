using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PIA_Model.Models
{
    public class CargoTypeRegulator : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("CargoType")]
        public int CargoTypeId { get; set; }

        [ForeignKey("Regulator")]
        public int RegulatorId { get; set; }


        public CargoType CargoType { get; set; }
        public Regulator Regulator { get; set; }
    }
}
