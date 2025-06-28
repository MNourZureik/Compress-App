using Compression_RAR.Algorithms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compresion_RAR.Algorithms.Pre_processing
{
    class TextFile
    {
        private readonly HuffmanCompressor compressor = new HuffmanCompressor();
        
        public void Compress(string inputFilePath , string outputFilePath)
        {
            byte[] text_file_bytes = File.ReadAllBytes(inputFilePath);
            compressor.Compress(text_file_bytes, outputFilePath);
        }

        public void DeCompress(string inputFilePath, string outputFilePath)
        {
            compressor.Decompress(inputFilePath, outputFilePath);
        }
    }
}
