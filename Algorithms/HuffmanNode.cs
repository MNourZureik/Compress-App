using System;
using System.Collections.Generic;

namespace Compression_RAR.Algorithms
{
    public class HuffmanNode : IComparable<HuffmanNode>
    {
        public byte? Character { get; set; }
        public int Frequency { get; set; } // Ensure this is set for all nodes
        public HuffmanNode Left { get; set; }
        public HuffmanNode Right { get; set; }

        private static int _idCounter = 0;
        public readonly int Id = _idCounter++;

        public int CompareTo(HuffmanNode other)
        {
            int freqComparison = Frequency.CompareTo(other.Frequency);
            if (freqComparison != 0)
                return freqComparison;

            if (Character.HasValue && other.Character.HasValue)
            {
                return Character.Value.CompareTo(other.Character.Value);
            }

            return Id.CompareTo(other.Id);
        }
    }
}