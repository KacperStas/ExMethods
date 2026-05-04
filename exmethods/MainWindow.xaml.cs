using System.Windows;

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Task1Button_Click(object sender, RoutedEventArgs e)
        {
            // 1. Get the user input
            string input = InputTextBox.Text;

            // 2. Call your extension method!
            string result = input.ToAlternateCase();

            // 3. Display the result in the output TextBox
            OutputTextBox.Text = result;
        }
    }
}