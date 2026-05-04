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

            // 2. Call the working Task 1 extension method
            string result = input.ToAlternateCase();

            // 3. Display the result
            OutputTextBox.Text = result;
        }

        private void Task2Button_Click(object sender, RoutedEventArgs e)
        {
            // 1. Get the user input
            string input = InputTextBox.Text;

            string result = input.RemoveVowels();
            // e.g., string result = input.RemoveVowels();

            // 2. Display placeholder text in the output TextBox
            OutputTextBox.Text = result;
        }
    }
}