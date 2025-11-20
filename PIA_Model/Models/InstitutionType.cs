using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PIA_Model.Models
{
    public class InstitutionType : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        [Display(Name = "Type")]
        public string Name { get; set; }
    }
}
