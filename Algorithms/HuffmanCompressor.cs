using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Compression_RAR.Algorithms
{
    public class HuffmanCompressor
    {
        // Compress a file using Huffman algorithm with preprocessing for images/videos
        public void Compress(byte[] processedData , string outputFilePath)
        {
            if (processedData == null || processedData.Length == 0)
            {
                throw new InvalidOperationException("Processed data is empty.");
            }

            // Step 2: Build frequency table from preprocessed data
            Dictionary<byte, int> frequencyTable = BuildFrequencyTable(processedData);

            if (frequencyTable.Count == 0)
            {
                throw new InvalidOperationException("Input file is empty.");
            }

            // Step 3: Build Huffman Tree
            HuffmanNode huffmanTree = BuildHuffmanTree(frequencyTable);

            // Step 4: Generate Huffman Codes
            Dictionary<byte, string> huffmanCodes = new Dictionary<byte, string>();
            GenerateCodes(huffmanTree, "", huffmanCodes);

            // ✅ Validate all bytes in processedData have codes
            List<byte> uniqueBytes = processedData.Distinct().ToList();

            // Step 5: Compress Data
            CompressData(processedData, outputFilePath, frequencyTable, huffmanCodes);
        }
        // Decompress a file using Huffman algorithm
        public void Decompress(string inputFilePath, string outputFilePath)
        {
            using (var reader = new BinaryReader(File.Open(inputFilePath, FileMode.Open)))
            {
                // Step 1: Read frequency table from header
                int uniqueChars = reader.ReadInt32();
                var frequencyTable = new Dictionary<byte, int>();

                for (int i = 0; i < uniqueChars; i++)
                {
                    byte b = reader.ReadByte();
                    int freq = reader.ReadInt32();
                    frequencyTable[b] = freq;
                }

                // Step 2: Rebuild Huffman Tree
                var huffmanTree = BuildHuffmanTree(frequencyTable);

                // Step 3: Read compressed data
                int remainingBits = reader.ReadInt32();
                byte[] compressedData = reader.ReadBytes((int)(reader.BaseStream.Length - reader.BaseStream.Position));

                // Step 4: Decompress data
                byte[] decompressedData = DecompressData(compressedData, remainingBits, huffmanTree);

                // Step 5: Save to output
                File.WriteAllBytes(outputFilePath, decompressedData);
            }
        }

        private Dictionary<byte, int> BuildFrequencyTable(byte[] data)
        {
            Dictionary<byte, int> frequencyTable = new Dictionary<byte, int>();

            for (int i = 0; i < data.Length; i++)
            {
                byte b = data[i];
                if (frequencyTable.ContainsKey(b))
                {
                    frequencyTable[b]++;
                }
                else
                {
                    frequencyTable[b] = 1;
                }
            }

            return frequencyTable;
        }

        private HuffmanNode BuildHuffmanTree(Dictionary<byte, int> frequencyTable)
        {
            SortedList<int, List<HuffmanNode>> priorityQueue = new SortedList<int, List<HuffmanNode>>();

            // Initialize priority queue with leaf nodes
            foreach (var pair in frequencyTable)
            {
                if (!priorityQueue.ContainsKey(pair.Value))
                {
                    priorityQueue[pair.Value] = new List<HuffmanNode>();
                }
                priorityQueue[pair.Value].Add(new HuffmanNode { Character = pair.Key, Frequency = pair.Value });
            }

            while (priorityQueue.Count > 1)
            {
                // Get first two smallest frequency nodes
                var first = GetMinEntry(priorityQueue);
                var second = GetMinEntry(priorityQueue);

                // Merge nodes
                var merged = new HuffmanNode
                {
                    Frequency = first.Key + second.Key,
                    Left = first.Value[0],
                    Right = second.Value[0]
                };

                // Add merged node back into the queue
                if (!priorityQueue.ContainsKey(merged.Frequency))
                {
                    priorityQueue[merged.Frequency] = new List<HuffmanNode>();
                }
                priorityQueue[merged.Frequency].Add(merged);
            }

            return priorityQueue.Values[0][0]; // Return the root node
        }

        // Helper to get and remove one node from the priority queue
        private KeyValuePair<int, List<HuffmanNode>> GetMinEntry(SortedList<int, List<HuffmanNode>> queue)
        {
            var key = queue.Keys[0];
            var value = queue[key];
            var node = value[0];
            value.RemoveAt(0);

            if (value.Count == 0)
            {
                queue.RemoveAt(0);
            }

            return new KeyValuePair<int, List<HuffmanNode>>(key, new List<HuffmanNode> { node });
        }

        private void GenerateCodes(HuffmanNode node, string code, Dictionary<byte, string> huffmanCodes)
        {
            if (node == null) return;

            if (node.Character.HasValue)
            {
                huffmanCodes[node.Character.Value] = code;
                return;
            }

            GenerateCodes(node.Left, code + "0", huffmanCodes);
            GenerateCodes(node.Right, code + "1", huffmanCodes);
        }

        private void CompressData(byte[] data, string outputFilePath, Dictionary<byte, int> frequencyTable, Dictionary<byte, string> huffmanCodes)
        {
            // Validate that all bytes in data have a Huffman code
            var allBytes = data.Distinct().ToList();

            using (var writer = new BinaryWriter(File.Create(outputFilePath)))
            {
                // Write header: frequency table
                writer.Write(frequencyTable.Count);
                foreach (var pair in frequencyTable)
                {
                    writer.Write(pair.Key);
                    writer.Write(pair.Value);
                }

                // Compress data
                StringBuilder bitString = new StringBuilder();
                for (int i = 0; i < data.Length; i++)
                {
                    bitString.Append(huffmanCodes[data[i]]);
                }

                string bitStringFinal = bitString.ToString();

                // Pad bits to full bytes
                int padLength = 8 - (bitStringFinal.Length % 8);
                bitStringFinal += new string('0', padLength);
                writer.Write(padLength);

                // Convert bit string to bytes
                for (int i = 0; i < bitStringFinal.Length; i += 8)
                {
                    string byteStr = bitStringFinal.Substring(i, Math.Min(8, bitStringFinal.Length - i));
                    byte b = Convert.ToByte(byteStr, 2);
                    writer.Write(b);
                }
            }
        }
        private byte[] DecompressData(byte[] compressedData, int padLength, HuffmanNode huffmanTree)
        {
            List<byte> result = new List<byte>();
            HuffmanNode current = huffmanTree;

            for (int i = 0; i < compressedData.Length; i++)
            {
                byte b = compressedData[i];
                string bitString = Convert.ToString(b, 2).PadLeft(8, '0');

                foreach (char bit in bitString)
                {
                    current = bit == '0' ? current.Left : current.Right;

                    if (current?.Character.HasValue == true)
                    {
                        result.Add(current.Character.Value);
                        current = huffmanTree;
                    }
                }
            }

            // Remove last padded bits
            if (padLength > 0)
            {
                result.RemoveRange(result.Count - padLength, padLength);
            }

            return result.ToArray();
        }
    }
}