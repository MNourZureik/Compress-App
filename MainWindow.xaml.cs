using Compresion_RAR.Algorithms.Pre_processing;
using System.Windows;

namespace Compresion_RAR
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Example: Compress a file
            TextFile _text = new TextFile();
            _text.Compress("D://text.txt" , "D://text.huff");

            _text.DeCompress("D://text.huff", "D://decompressed.txt");
        }
    }
}
