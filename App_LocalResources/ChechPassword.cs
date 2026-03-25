using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace ERPTrust
{
    public class ChechPassword
    {
        public static void Check(CustomValidator PasswordValidator, ServerValidateEventArgs args)
        {
            string password = args.Value;
            args.IsValid = false;
            if (password.Length < 8)
            {
                PasswordValidator.ErrorMessage = "Password must contain minimum 8 characters.";
                return;
            }

            bool flag = false;
            foreach (char ch in password)
            {
                if (ch >= 'A' && ch <= 'Z')
                {
                    flag = true;
                    break;
                }
            }
            if (!flag)
            {
                PasswordValidator.ErrorMessage = "Password must contain atleast one uppercase character.";
                return;
            }

            flag = false;
            foreach (char ch in password)
            {
                if (ch >= 'a' && ch <= 'z')
                {
                    flag = true;
                    break;
                }
            }
            if (!flag)
            {
                PasswordValidator.ErrorMessage = "Password must contain atleast one lowercase character.";
                return;
            }

            flag = false;
            foreach (char ch in password)
            {
                if (ch >= '0' && ch <= '9')
                {
                    flag = true;
                    break;
                }
            }
            if (!flag)
            {
                PasswordValidator.ErrorMessage = "Password must contain atleast one number.";
                return;
            }

            flag = false;
            string specialChar = "`~!@#$%^&*()_-+={}[]:\"|; '\\<>?,./ ";
            foreach (char ch in specialChar)
            {
                if (password.Contains(ch))
                {
                    flag = true;
                    break;
                }
            }
            if (!flag)
            {
                PasswordValidator.ErrorMessage = "Password must contain atleast one special character.";
                return;
            }

            args.IsValid = true;
            return;
        }
    }
}