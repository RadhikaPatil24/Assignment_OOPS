using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulator
{
    class Compressor
    {
        public string Compress(string input)
        {
            if (string.IsNullOrEmpty(input))
                return "";

            StringBuilder result = new StringBuilder();
            
            int count = 1;
            char currentChar = input[0];

            for (int i = 1; i < input.Length; i++)
            {
                if (input[i] == currentChar)
                {
                    count++;
                }
                else
                {
                    result.Append(currentChar);
                    result.Append(count);           
                    currentChar = input[i];
                    count = 1;
                }
            }

            result.Append(currentChar);
            result.Append(count);

            return result.ToString();
        }

        public string Decompress(string input)
        {
            if (string.IsNullOrEmpty(input))
                return "";

            StringBuilder result = new StringBuilder();

            for (int i = 0; i < input.Length; i += 2)
            {
                char character = input[i];
                int count = int.Parse(input[i + 1].ToString());

                for (int j = 0; j < count; j++)
                {
                    result.Append(character);
                }
            }

            return result.ToString();
        }
    }

}
