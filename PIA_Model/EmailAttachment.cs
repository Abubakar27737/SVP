using MimeKit;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model
{
    public class EmailAttachment
    {
        public string FileName { get; set; }
        public byte[] Data { get; set; }
        public ContentType ContentType { get; set; }
    }
}
