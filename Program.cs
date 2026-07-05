using System;

namespace NumberGuesser
{
    class Program
    {
        static void Main(string[] args)
        {

            GetAppInfo(); // run starting info

            GreetUser();


            while (true)
            {


                //new random number

                Random random = new Random();

                int correctNumber = random.Next(1, 10);

                //init guess var

                int guess = 0;
                Console.WriteLine("Guess a number between 1 and 10");

                while (guess != correctNumber)
                {


                    string input = Console.ReadLine();
                    //making sure its a number 
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    if (!int.TryParse(input, out guess))
                    {
                        PrintColourMessage(ConsoleColor.DarkRed, "Please enter a number");


                        continue;


                    }


                    //turn to int

                    guess = Int32.Parse(input);
                    Console.WriteLine("That isn't right, try again");

                    //guess  to correct
                    if (guess != correctNumber)
                    {

                        if (guess < correctNumber)
                        {
                            PrintColourMessage(ConsoleColor.DarkRed, "Your guess is too small");
                        }
                        if (guess > correctNumber)
                        {
                            PrintColourMessage(ConsoleColor.DarkRed, "Guess is too high");

                        }


                    }
                    Console.ResetColor();
                }

                if (guess == correctNumber)
                {
                   PrintColourMessage(ConsoleColor.Green, "You win!!");

                    //play again?
                    Console.WriteLine("Do you want to play again?(Y/N)");

                    string answer = Console.ReadLine().ToUpper();

                    if (answer == "Y")
                    {
                        continue;
                    }
                    else if (answer == "N")
                    {
                        return;
                    }
                    else
                    {
                        return;

                    }
                }
            }


            //display app info
            static void GetAppInfo()
            {
                //set app vars
                string appName = "Number Guesser";
                string appVersion = "1.0.0";
                string appAuthor = "Siobhan";

                //change text colour
                Console.ForegroundColor = ConsoleColor.DarkMagenta;


                Console.WriteLine("{0}: Version {1} by {2}", appName, appVersion, appAuthor);

                //reset text colour
                Console.ResetColor();
            }

            // get user name
            static void GreetUser()
            {
                //ask name

                Console.WriteLine("What is your name?");

                //input name
                string inputName = Console.ReadLine();

                Console.WriteLine($"Do you want to play a game {inputName}?");
            }
            ;

            static void PrintColourMessage(ConsoleColor colour, string message)
            {
                Console.ForegroundColor = colour;
                Console.WriteLine(message);
                Console.ResetColor();
            }

        }
    }
}