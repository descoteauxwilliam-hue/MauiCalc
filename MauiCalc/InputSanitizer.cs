
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;


namespace MauiCalc
{
    internal class InputSanitizer
    {
        Regex regex;

        public InputSanitizer()
        {
            regex = new Regex(@"^-?[0-9]+((\.[0-9]*)?)$");
        }
        public void map(string input, Action<string> a)
        {
            if (regex.IsMatch(input))
            {
                a(input);
            };
        }
    }
}
