using System.Windows;

namespace Compresion_RAR
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void FileSectionButton_Click(object sender, RoutedEventArgs e)
        {
            FileSectionWindow fileWindow = new FileSectionWindow();
            fileWindow.Owner = this;
            fileWindow.Show();
        }

        private void FolderSectionButton_Click(object sender, RoutedEventArgs e)
        {
            FolderSectionWindow folderWindow = new FolderSectionWindow();
            folderWindow.Owner = this;
            folderWindow.Show();
        }
    }
}