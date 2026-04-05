using System;
using System.Windows;
using System.Windows.Media;

namespace UI_Number_Guess_Game
{
    public partial class MainWindow : Window
    {
        private int secretNumber;
        private int attempts;
        private Random random = new Random();

        public MainWindow()
        {
            InitializeComponent();
            StartNewGame();
        }

        private void StartNewGame()
        {
            secretNumber = random.Next(1, 101);
            attempts = 0;
            AttemptsText.Text = "Attempts: 0";
            FeedbackText.Text = "";
            HintText.Text = "";
            GuessInput.Text = "";
            GuessInput.IsEnabled = true;
            GuessButton.IsEnabled = true;
            PlayAgainButton.Visibility = Visibility.Collapsed;
        }

        private void GuessButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(GuessInput.Text, out int guess))
            {
                FeedbackText.Text = "⚠ Enter a valid number!";
                FeedbackText.Foreground = new SolidColorBrush(Colors.OrangeRed);
                return;
            }

            if (guess < 1 || guess > 100)
            {
                FeedbackText.Text = "⚠ Number must be 1 - 100!";
                FeedbackText.Foreground = new SolidColorBrush(Colors.OrangeRed);
                return;
            }

            attempts++;
            AttemptsText.Text = $"Attempts: {attempts}";

            if (guess < secretNumber)
            {
                FeedbackText.Text = "📉 Too Low!";
                FeedbackText.Foreground = new SolidColorBrush(Colors.CornflowerBlue);
                HintText.Text = "Try a higher number";
            }
            else if (guess > secretNumber)
            {
                FeedbackText.Text = "📈 Too High!";
                FeedbackText.Foreground = new SolidColorBrush(Colors.OrangeRed);
                HintText.Text = "Try a lower number";
            }
            else
            {
                // Won!
                if (attempts <= 5)
                    FeedbackText.Text = "🎉 Amazing! You're a genius!";
                else if (attempts <= 10)
                    FeedbackText.Text = "😊 Good job! You got it!";
                else
                    FeedbackText.Text = "😅 You got there eventually!";

                FeedbackText.Foreground = new SolidColorBrush(Colors.Gold);
                HintText.Text = $"The number was {secretNumber}. You took {attempts} attempts!";
                GuessInput.IsEnabled = false;
                GuessButton.IsEnabled = false;
                PlayAgainButton.Visibility = Visibility.Visible;
            }

            GuessInput.Clear();
            GuessInput.Focus();
        }

        private void PlayAgainButton_Click(object sender, RoutedEventArgs e)
        {
            StartNewGame();
        }
    }
}