using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Book_Application.Helpers
{
    internal class CheckInputs
    {
        public static string  CheckInputToEmpty()
        {
            string input = "";
            while (true)
            {
                 input = Console.ReadLine().Trim();
                if (string.IsNullOrEmpty(input))
                {
                    
                    "Input Can not be empty!".ShowError();
                    
                }
                else break;


            }
             return input;
        }
        public static int TryConvertToInt()
        {

            string input = "";
            int num = 0;
            while (true)
            {

            input=CheckInputToEmpty().Trim();
            bool check = int.TryParse(input, out num);
                if (!check)
                {
                    "Enter a number".ShowError();
                }
                else break;
            }
            return num;

        }

        public static string Checkmail()
        {
            string email = "";
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            while (true)
            {
                email=CheckInputToEmpty();
                if (!Regex.IsMatch(email, pattern))
                {
                    "Wrong Email  format!Try again!!".ShowError();
                }
                else break;

            }
            return email;
        }
    }
}
