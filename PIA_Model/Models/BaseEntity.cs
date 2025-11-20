using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PIA_Model.Models
{
    public class BaseEntity
    {
        public BaseEntity()
        {
            IsActive = true;
        }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        [ForeignKey("ModifiedByUser")] public string ModifiedBy { get; set; }
        [ForeignKey("CreatedByUser")] public string CreatedBy { get; set; }
        public bool IsActive { get; set; }

        public PIAUser ModifiedByUser { get; set; }
        public PIAUser CreatedByUser { get; set; }
    }

}
