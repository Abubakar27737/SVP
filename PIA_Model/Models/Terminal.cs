using PIA_Model.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PIA_Model.Models
{
    public class Terminal : BaseEntity
    {
        public int Id { get; set; }
        public int CountryID { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Code { get; set; }

        public Country Country { get; set; }
    }
}
