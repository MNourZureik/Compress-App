using System;
using System.Windows;
using Microsoft.Win32;

namespace Compresion_RAR
{
    public partial class FolderSectionWindow : Window
    {
        public FolderSectionWindow()
        {
            InitializeComponent();
        }

        private void CompressFoldersButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new Ookii.Dialogs.Wpf.VistaFolderBrowserDialog(); // Use VistaFolderBrowserDialog for better UX
                if (dialog.ShowDialog() == true)
                {
                    SaveFileDialog saveFileDialog = new SaveFileDialog
                    {
                        Filter = "Compressed File (*.huff)|*.huff"
                    };

                    if (saveFileDialog.ShowDialog() == true)
                    {
                        /*
                        // Recursively compress all files in the folder
                        string[] files = Directory.GetFiles(dialog.SelectedPath, "*.*", SearchOption.AllDirectories);
                        HuffmanCompressor compressor = new HuffmanCompressor();
                        foreach (string file in files)
                        {
                            string compressedPath = Path.ChangeExtension(file, ".huff");
                            compressor.Compress(file, compressedPath);
                        }
                        MessageBox.Show("Folder compression completed!");
                        */
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void DecompressFoldersButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new Ookii.Dialogs.Wpf.VistaFolderBrowserDialog();
                if (dialog.ShowDialog() == true)
                {
                    SaveFileDialog saveFileDialog = new SaveFileDialog
                    {
                        Filter = "All Files (*.*)|*.*"
                    };

                    if (saveFileDialog.ShowDialog() == true)
                    {
                        /*
                        // Recursively decompress all .huff files
                        string[] files = Directory.GetFiles(dialog.SelectedPath, "*.huff", SearchOption.AllDirectories);
                        HuffmanCompressor compressor = new HuffmanCompressor();
                        foreach (string file in files)
                        {
                            string decompressedPath = Path.ChangeExtension(file, ".txt"); // Adjust as needed
                            compressor.Decompress(file, decompressedPath);
                        }
                        MessageBox.Show("Folder decompression completed!");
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