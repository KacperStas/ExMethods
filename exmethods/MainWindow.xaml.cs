using System.Windows;
using System.Linq;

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
            string input = InputTextBox.Text;


            string result = input.ToAlternateCase();
            OutputTextBox.Text = result;

            OutputTextBox.Text = result;
        }

        private void Task2Button_Click(object sender, RoutedEventArgs e)
        {
            string input = InputTextBox.Text;


            string result = input.RemoveVowels();
            OutputTextBox.Text = result;

            OutputTextBox.Text = result;
        }

        private void Task3Button_Click(object sender, RoutedEventArgs e)
        {
            string input = InputTextBox.Text;


            int[] lengths = input.GetWordLengths();
            OutputTextBox.Text = string.Join(", ", lengths);
        }

        private void Task4Button_Click(object sender, RoutedEventArgs e)
        {
            string input = InputTextBox.Text;

            
            bool isProper = input.IsProperSentence();
            OutputTextBox.Text = isProper ? "Proper Sentence" : "Not a Proper Sentence";

        }

        private void Task5Button_Click(object sender, RoutedEventArgs e)
        {
            // 1. Get the user input
            string input = InputTextBox.Text;

            
            char mostFrequentChar = input.Replace(" ", "").GetMostFrequentElement();
            OutputTextBox.Text = $"Most frequent character: '{mostFrequentChar}'";




        }
    }
}