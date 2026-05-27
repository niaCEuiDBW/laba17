using System.Windows;

namespace laba17
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnTask1_Click(object sender, RoutedEventArgs e)
        {
            Task1Window win = new Task1Window();
            win.ShowDialog();
        }

        private void BtnTask2_Click(object sender, RoutedEventArgs e)
        {
            Task2Window win = new Task2Window();
            win.ShowDialog();
        }
    }
}