using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Text;

namespace PIA_Model.Services.ActiveDirectory
{
    public class ActiveDirectory
    {
        public static bool IsInAD(string username, string password, out string message)
        {
            bool isIn = false;
            message = "";
            string _path = "LDAP://172.24.90.152:389";
            string _domainUsername = "CENBANK" + "\\" + username;
            DirectoryEntry entry = new DirectoryEntry(_path, _domainUsername, password);
            try
            {
                //  var obj = entry.NativeObject;
                var search = new DirectorySearcher(entry);
                var input = "(SAMAccountName=" + username + ")";
                //search.Filter = "(SAMAccountName=" + username + ")";
                search.Filter = SanitizeInput(input);
                var result = search.FindOne();
                if (result == null)
                {
                    return false;
                }

                isIn = true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return isIn;
        }

        //public static ResultPropertyCollection SearchAD(string username, out string message)
        //{
        //    message = "";
        //    string _path = "LDAP://172.24.90.152";
        //    string _domainUsername = "CENBANK" + "\\" + "obaigbona24519";
        //    DirectoryEntry entry = new DirectoryEntry(_path, _domainUsername, "xxxxx!");
        //    try
        //    {
        //        //  var obj = entry.NativeObject;
        //        var search = new DirectorySearcher(entry);
        //        search.Filter = "(SAMAccountName=" + username + ")";
        //        var result = search.FindOne();

        //        if (result == null)
        //        {
        //            return null;
        //        }

        //        return result.Properties;
        //    }
        //    catch (Exception ex)
        //    {
        //        message = ex.Message;
        //    }
        //    return null;
        //}

        private static string SanitizeInput(string input)
        {
            // Replace common LDAP special characters
            return input
                .Replace("\\", "\\5c")
                .Replace("*", "\\2a")
                //.Replace("(", "\\28")
                //.Replace(")", "\\29")
                .Replace("\0", "\\00");
        }
    }
}
