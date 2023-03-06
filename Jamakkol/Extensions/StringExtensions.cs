using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Jamakkol.Extensions
{
    public static class StringExtensions
    {
        public static string ToCamelCase(this string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            string[] words = input.Split(new[] { ' ', '-', '_' }, StringSplitOptions.RemoveEmptyEntries);

            StringBuilder sb = new StringBuilder();
            sb.Append(words[0].ToLower());

            for (int i = 1; i < words.Length; i++)
            {
                sb.Append(words[i].Substring(0, 1).ToUpper());
                sb.Append(words[i].Substring(1).ToLower());
            }

            return sb.ToString();
        }

        public static string ToPascalCase(this string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            string[] words = input.Split(new[] { ' ', '-', '_' }, StringSplitOptions.RemoveEmptyEntries);

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < words.Length; i++)
            {
                sb.Append(words[i].Substring(0, 1).ToUpper());
                sb.Append(words[i].Substring(1).ToLower());
            }

            return sb.ToString();
        }
        public static string ToPascalCaseWithSpaces(this string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            StringBuilder sb = new StringBuilder();

            bool capitalizeNext = true;
            foreach (char c in input)
            {
                if (char.IsWhiteSpace(c))
                {
                    capitalizeNext = true;
                }
                else if (capitalizeNext)
                {
                    sb.Append(char.ToUpper(c));
                    capitalizeNext = false;
                }
                else
                {
                    sb.Append(char.ToLower(c));
                }
            }

            return sb.ToString();
        }

        public static void ToYearMonthDayString(this string dateString, out int year, out int month, out int day)
        {
            DateTime date = DateTime.ParseExact(dateString, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            year = int.Parse(date.ToString("yyyy"));
            month = int.Parse(date.ToString("MM"));
            day = int.Parse(date.ToString("dd"));
        }

        public static string[] SplitString(string inputString)
        {
            string[] initial = inputString.Split(new string[] { " N ", " S " }, StringSplitOptions.RemoveEmptyEntries);
            inputString = inputString.Substring(0, initial[0].Length - 3);

            string[] final = inputString.Split("″");
            return final;

        }
        public static string[] SplitString2(string inputString)
        {

            string[] final = new string[4];

            // Define the regular expression pattern
            string pattern = @"([a-zA-Z]+)\s+([\d°′″\s]+)";

            // Process the input string
            MatchCollection matches = Regex.Matches(inputString, pattern);
            int i = 0;
            foreach (Match match in matches)
            {
                string word = match.Groups[1].Value;
                string numbers = match.Groups[2].Value.Trim();

                final[i] = word;
                i++;
                final[i] = numbers;
                i++;
            }

            foreach (string s in final)
            {
                Console.WriteLine(s);
            }

            string[] newString = { final[0], final[1] + " " + final[2] + " " + final[3] };
            return newString;
        }

        public static string[] SplitString3(string inputString)
        {
            string part1 = "";
            string part3 = "";
            string part2 = "";
            // Split the input string into two parts: alphabetic substring and numeric substring
            string alphabeticSubstring = inputString.Substring(0, inputString.IndexOfAny("0123456789".ToCharArray()));
            string numericSubstring = inputString.Substring(alphabeticSubstring.Length);

            // Extract the desired parts from the numeric substring
            part2 = "";
            for (int i = 0; i < numericSubstring.Length; i++)
            {
                if (char.IsDigit(numericSubstring[i]) || numericSubstring[i] == '.')
                {
                    part2 += numericSubstring[i];
                }
                else
                {
                    break;
                }
            }
            part3 = numericSubstring.Substring(part2.Length);

            // Find the index of the first numeric character
            int index = 0;
            for (int i = 0; i < inputString.Length; i++)
            {
                if (char.IsDigit(inputString[i]))
                {
                    index = i;
                    break;
                }
            }

            // Extract the desired parts from the input string
            part1 = inputString.Substring(0, index);
            part2 = "";
            for (int i = index; i < inputString.Length; i++)
            {
                if (char.IsDigit(inputString[i]) || inputString[i] == '.')
                {
                    part2 += inputString[i];
                }
                else
                {
                    break;
                }
            }
            part3 = inputString.Substring(index + part2.Length);


            string[] newString = { part1, part2, part3 };
            return newString;
        }

        public static string[] SplitString4(string inputString)
        {
            string alphabeticSubstring = string.Empty;
            string numericSubstring = string.Empty;
            // Define the regular expression pattern
            string pattern = @"([a-zA-Z]+)(\d+\.?\d*)";

            // Process the first input string
            Match match = Regex.Match(inputString, pattern);
            if (match.Success)
            {
                alphabeticSubstring = match.Groups[1].Value;
                numericSubstring = match.Groups[2].Value;
                Console.WriteLine(alphabeticSubstring);
                Console.WriteLine(numericSubstring);
            }
            string[] newString = { alphabeticSubstring, numericSubstring };
            return newString;

        }

    }
}
