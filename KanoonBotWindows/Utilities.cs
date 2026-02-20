using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KanoonBotWindows
{
    public static class Utilities
    {
        public static string ToEnglishNumbers(this string input)
        {
            StringBuilder sbEnglishNumbers = new StringBuilder(string.Empty);

            for (int i = 0; i < input.Length; i++)
            {
                if (char.IsDigit(input[i]))
                {
                    sbEnglishNumbers.Append(char.GetNumericValue(input, i));
                }
                else
                {
                    sbEnglishNumbers.Append(input[i].ToString());
                }
            }

            return sbEnglishNumbers.ToString();
        }
    }
}
