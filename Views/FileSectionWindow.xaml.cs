using System;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using Compresion_RAR.Algorithms;

namespace Compresion_RAR
{
    public partial class FileSectionWindow : Window
    {
        public FileSectionWindow()
        {
            InitializeComponent();
        }

        private void CompressFilesButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Multiselect = true,
                    Filter = "All Files (*.*)|*.*"
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    SaveFileDialog saveFileDialog = new SaveFileDialog
                    {
                        Filter = "Compressed File (*.huff)|*.huff"
                    };

                    if (saveFileDialog.ShowDialog() == true)
                    {
                        /*
                        HuffmanCompressor compressor = new HuffmanCompressor();
                        foreach (string file in openFileDialog.FileNames)
                        {
                            compressor.Compress(file, Path.ChangeExtension(file, ".huff"));
                        }
                        MessageBox.Show("Compression completed!");
                        */
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void DecompressFilesButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Multiselect = true,
                    Filter = "Compressed Files (*.huff)|*.huff"
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    SaveFileDialog saveFileDialog = new SaveFileDialog
                    {
                        Filter = "All Files (*.*)|*.*"
                    };

                    if (saveFileDialog.ShowDialog() == true)
                    {
                        /*
                        HuffmanCompressor compressor = new HuffmanCompressor();
                        foreach (string file in openFileDialog.FileNames)
                        {
                            compressor.Decompress(file, Path.ChangeExtension(file, ".txt")); // Adjust extension as needed
                        }
                        MessageBox.Show("Decompression completed!");
                        */
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
    }
}