namespace SecretaryProblem
{
    using System.Numerics;
    internal class MyRandom
    {
        Random rng;
        public MyRandom()
        {
            rng = new Random();
        }
        public BigInteger Next()
        {
            BigInteger output = 1;
            while (true)
            {
                int coinFlip = rng.Next(2);
                if (coinFlip == 0)
                {
                    return output;
                }
                output *= rng.Next(11);
                output += rng.Next(101);
            }
        }
    }
    internal class Game
    {
        int sizeOfList;
        MyRandom rng;
        BigInteger[] numbers;
        BigInteger max;
        public Game(int n)
        {
            if (n < 1)
            {
                throw new Exception($"Invalid value for number of numbers in list: {n}");
            }
            sizeOfList = n;
            rng = new MyRandom();
            numbers = new BigInteger[n];
            numbers[0] = rng.Next();
            max = numbers[0];
            for (int i = 1; i < n; i++)
            {
                numbers[i] = rng.Next();
                if (numbers[i] > max)
                {
                    max = numbers[i];
                }
            }
        }
        public void PlayGame()
        {
            PrintOpening();
            for (int i = 0; i < sizeOfList - 1; i++)
            {
                BigInteger nextNumber = numbers[i];
                bool playerChoice = DisplayNumberAndGetInput(nextNumber);
                if (playerChoice)
                {
                    EvaluateChoice(nextNumber);
                    return;
                }
            }
            var lastNumber = numbers[sizeOfList - 1];
            Console.WriteLine($"The last item on the list is {lastNumber}");
            Console.WriteLine("Since you have not yet picked a number this one is chosen for you");
            EvaluateChoice(lastNumber);
        }
        void EvaluateChoice(BigInteger playerChoice)
        {
            if (playerChoice != max)
            {
                DisplayLosingMessage(playerChoice);
                return;
            }
            else
            {
                DisplayWinningMessage();
                return;
            }
        }
        void DisplayWinningMessage()
        {
            Console.WriteLine($"You won!  You picked the max of {max}");
            PrintEntireList();
        }
        void DisplayLosingMessage(BigInteger playerChoice)
        {
            Console.WriteLine($"You Lost!  You picked: {playerChoice} but the max was: {max}");
            PrintEntireList();
        }
        void PrintEntireList()
        {
            Console.WriteLine("Complete list of numbers was:");
            foreach (var v in numbers)
            {
                Console.WriteLine(v);
            }
        }
        bool DisplayNumberAndGetInput(BigInteger number)
        {
            while (true)
            {
                Console.WriteLine($"Next number is {number}");
                Console.WriteLine("Do you wish to choose this number? (y/n)");
                string? input = Console.ReadLine();
                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("Invalid input");
                    continue;
                }
                input = input.Trim().ToLower();
                if (input == "y")
                {
                    return true;
                }
                if (input == "n")
                {
                    return false;
                }
                Console.WriteLine("Invalid input");
            }
        }
        void PrintOpening()
        {
            Console.WriteLine($"You will be given a list of {sizeOfList} numnbers, one at a time");
            Console.WriteLine("After each number you will be given a choice, either choose it, or discard it forever.");
            Console.WriteLine($"Your goal is to choose the largest of the {sizeOfList} numbers");
            Console.WriteLine("Remember, after you discard a number, your chance to choose it is gone forever.");
            Console.WriteLine("Choose wisely");
        }
    }
    internal class Program
    {
        const int n = 11;
        static void Main(string[] args)
        {
            while (true)
            {
                var g = new Game(n);
                g.PlayGame();
                Console.WriteLine("Press Y to play again");
                string? input = Console.ReadLine();
                if (input == null)
                {
                    return;
                }
                if (input != "Y" && input != "y")
                {
                    return;
                }
            }
        }
    }
}
