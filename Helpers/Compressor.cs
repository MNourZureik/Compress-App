using Compresion_RAR.Algorithms.Pre_processing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compresion_RAR.Algorithms
{
    class Compressor
    {
       public void Compress(string inputPath , string outputPath)
       {
            if (inputPath.EndsWith(".txt"))
            {
                TextFile _textCompressor = new TextFile();
                _textCompressor.Compress(inputPath , outputPath);
            }
            else if (inputPath.EndsWith(".png") || inputPath.EndsWith(".jpg"))
            {
                ImageFile _imageCompressor = new ImageFile();
                _imageCompressor.Compress(inputPath , outputPath);
            }
            else if (inputPath.EndsWith(".mp4"))
            {
                VideoFile _videoCompressor = new VideoFile();
                _videoCompressor.Compress(inputPath, outputPath);
            }
            else if (inputPath.EndsWith(".wav") || inputPath.EndsWith(".mp3"))
            {
                AudioFile _audioCompressor = new AudioFile();
                _audioCompressor.Compress(inputPath, outputPath);
            }
        }
    }
}
