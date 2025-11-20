using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PIA_Model.Models
{
    public class ApplicationVariable : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public string VariableName { get; set; }
        public string Category { get; set; }
        public string Type { get; set; }
        public string Value { get; set; }
    }
}
