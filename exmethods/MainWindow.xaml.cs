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

            // 2. Call the working Task 2 extension method

            string result = input.RemoveVowels();
            OutputTextBox.Text = result;

            // Placeholder output
            OutputTextBox.Text = result ;
        }

        private void Task3Button_Click(object sender, RoutedEventArgs e)
        {
            // 1. Get the user input
            string input = InputTextBox.Text;


            int[] lengths = input.GetWordLengths();
            string result = string.Join(", ", lengths); // Joins the array elements like "3, 2, 4"
            OutputTextBox.Text = result;

            // 2. Display placeholder text in the output TextBox
            OutputTextBox.Text = result;
        }
    }
}