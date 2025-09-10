using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulator
{
    class Program
    {
        static void Main()
        {
            Compressor compressor = new Compressor();

            string original = "aaabbc";
            string compressed = compressor.Compress(original);
            string decompressed = compressor.Decompress(compressed);

            Console.WriteLine("Input: " + original);
            Console.WriteLine("Compressed: " + compressed);
            Console.WriteLine("Decompressed: " + decompressed);
        }
    }

}
