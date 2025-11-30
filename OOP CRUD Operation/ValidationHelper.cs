using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace OOP_CRUD_Operation
{
    internal static class ValidationHelper
    {
        public static bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static bool IsValidPhone(string phone)
        {
            return Regex.IsMatch(phone, @"^01[0,1,2,5][0-9]{8}$");
        }


        public static bool IsRequired(string text)
        {
            return !string.IsNullOrWhiteSpace(text);
        }
    }
}
