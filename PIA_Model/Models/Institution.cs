using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PIA_Model.Models
{
    public class Institution : BaseEntity
    {
        [Key, DataType(DataType.Text), MaxLength(15), Display(Name = "Institution Code")]
        public string InstitutionCode { get; set; }

        [DataType(DataType.Text), MaxLength(250), Display(Name = "Address")]
        public string Address { get; set; }

        [DataType(DataType.Text), MaxLength(250), Display(Name = "Name")]
        public string Name { get; set; }

        [DataType(DataType.Text), MaxLength(3), Display(Name = "Short Name")]
        public string ShortName { get; set; }

        [ForeignKey("InstitutionType")]
        public int InstitutionTypeId { get; set; }

        [DataType(DataType.EmailAddress), MaxLength(250), Display(Name = "Email Address")]
        public string Email { get; set; }

        [DataType(DataType.Text), MaxLength(250), Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

        public int? LastRFINumber { get; set; }
        public string DaemonUsername { get; set; }
        public string DaemonPassword { get; set; }

        public InstitutionType InstitutionType { get; set; }
    }
}
