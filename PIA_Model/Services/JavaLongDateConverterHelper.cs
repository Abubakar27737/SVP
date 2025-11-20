using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Services
{
    public static class JavaLongDateConverterHelper
    {
        public static DateTime? Convert(long? javaLongDate)
        {
            if (javaLongDate == null)
                return null;
            DateTime dateTime = new DateTime(1970, 1, 1).AddSeconds((double)javaLongDate);
            return dateTime;
        }
    }
}
