using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MathExercises
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int ExceriseNumber = 0;
        int count = 0;
        int countMistake = 0;
        double trueAns;

        int corrects = 0;

        public MainWindow()
        {
            InitializeComponent();

            mainScreen.Visibility = Visibility.Collapsed;
            exerciseText.Visibility = Visibility.Collapsed;
            exerciseNum.Visibility = Visibility.Collapsed;
            checkButton.Visibility = Visibility.Collapsed;
            isCorrect.Visibility = Visibility.Collapsed;
            contButton.Visibility = Visibility.Collapsed;

        }

        private void startButton_Click(object sender, RoutedEventArgs e)
        {
            startButton.Visibility = Visibility.Collapsed;
            welcomeText.Visibility = Visibility.Collapsed;

            mainScreen.Visibility = Visibility.Visible;
            exerciseText.Visibility = Visibility.Visible;
            exerciseNum.Visibility = Visibility.Visible;
            checkButton.Visibility = Visibility.Visible;

            int num1 = new Random().Next(1, 11);
            int num2 = new Random().Next(1, 11);
            int randForChar = new Random().Next(4);

            char[] options = { '+', '-', '*', '/' };

            char randChosen = options[randForChar];

            randomNum1.Text = num1.ToString();
            sign.Text = randChosen.ToString();
            randomNum2.Text = num2.ToString();

            ExceriseNumber++;
            exerciseNum.Text = ExceriseNumber.ToString();
        }

        private void checkButton_Click(object sender, RoutedEventArgs e)
        {
            double ans = double.Parse(Answer.Text);
            char charChar = char.Parse(sign.Text);

            int num1a = int.Parse(randomNum1.Text);
            int num2a = int.Parse(randomNum2.Text);
            int savedCount = count;
            trueAns = 0;
         
            switch (charChar)
            {
                case '+':
                    if (ans == num1a + num2a)
                    { 
                        trueAns = num1a + num2a;
                        count++;
                    }
                    break;

                case '-':
                    if (ans == num1a - num2a)
                    {
                        trueAns = num1a - num2a;
                        count++;
                    }
                    break;


                case '*':
                    if (ans == num1a * num2a)
                    {
                        trueAns = num1a * num2a;
                        count++;
                    }
                    break;


                case '/':
                    //if (num1a > num2a)
                  //  {
                        if (ans == Math.Round((double)num1a / num2a, 2))
                        {
                            trueAns = Math.Round((double)num1a / num2a, 2);
                            count++;
                        }
                  //  }
                //    else if (num1a < num2a)
                 //   {
                    //    if (ans == Math.Round((double)num2a / num1a, 2))
                    //    {
                     //       trueAns = (double)num2a / num1a;
                     //       count++;
                    //    }
                 //   }
                    break;

            }

            if (countMistake == 2)
            {
                mistake(sender, e);
                checkButton.Visibility = Visibility.Collapsed;
            }
            if (count - 1 == savedCount)
            {
                isCorrect.Text = "CORRECT";
                corrects++;
                isCorrect.Visibility = Visibility.Visible;
                contButton.Visibility = Visibility.Visible;
            }
            else
            {
                isCorrect.Text = "WRONG TRY AGAIN";
                isCorrect.Visibility = Visibility.Visible;
                Answer.Text = "";
                countMistake++;

            }
        }

        private void contButton_Click(object sender, RoutedEventArgs e)
        {
            isCorrect.Visibility = Visibility.Collapsed;
            contButton.Visibility = Visibility.Collapsed;
            Answer.Text = "";
            if (ExceriseNumber >= 10)
                ending();

            else
                startButton_Click(sender, e);
        }



        private void ending()
        {
            mainScreen.Visibility = Visibility.Collapsed;
            exerciseText.Visibility = Visibility.Collapsed;
            exerciseNum.Visibility = Visibility.Collapsed;
            checkButton.Visibility = Visibility.Collapsed;

            grade.Visibility = Visibility.Visible;
            isCorrect.Visibility = Visibility.Collapsed;
            contButton.Visibility = Visibility.Collapsed;
            grade.Text = "הציון שלך הוא " + (corrects * 10 - countMistake);
            restart.Visibility = Visibility.Visible;


        }

        private void restart_Click(object sender, RoutedEventArgs e)
        {
            restart.Visibility = Visibility.Collapsed;
            ExceriseNumber = 0;
            grade.Visibility = Visibility.Collapsed;

            startButton_Click(sender, e);
        }


        private void mistake(object sender, RoutedEventArgs e)
        {
            isCorrect.Text = "WRONG TRY sss";
            contButton.Visibility = Visibility.Visible;
        }




        // 13/11/26 you were trying to make the "stop after 3 tries" work and u couldnt u failure also for infinite numbers after 0 no worky
        // 27/11/26 it finally stops after 3 tries, and rounds it to 0.xx . gotta figure out the / thing cuz it weird. and how to make it show answer.
    }
}