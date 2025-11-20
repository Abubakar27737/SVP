using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Helper.Extensions
{
    public static class JavaLongToDateTimeConverter
    {
        public static DateTime ConvertToDateTime(this long value)
        {
            DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return UnixEpoch.AddMilliseconds(value);
        }
    }
}
