
string? playAgain = "yes";

do
{
    //Console.Clear();
    Console.WriteLine("Select from the following options:");
    Console.WriteLine("1: User Info, 2: Number Addition, 3: Number Division, 4: Number Comparison, 5: First 10 Numbers, 6: Basic Calculator, 7: Quit Application");
    int selection;
    string? __selectionInput = Console.ReadLine();
    if (!int.TryParse(__selectionInput, out selection))
    {
        Console.WriteLine("Please enter a valid numeric selection (1-7). Press any key to continue.");
        Console.ReadKey();
        continue;
    }
    switch (selection)
    {
        case 1:
            UserInfo();
            break;
        case 2:
            NumberAddition();
            break;
        case 3:
            NumberDivision();
            break;
        case 4:
            NumberComparrison();
            break;
        case 5:
            FirstTenNumbers();
            break;
        case 6:
            BasicCalculator();
            break;
        case 7:
            playAgain = "quit";
            break;
        default:
            Console.WriteLine("Please select from the listed options");
            break;
    }
} while (playAgain != "quit");

static void UserInfo()
{
    string name = "Mr Cookie Monster";
    int age = 30;
    string address = "1122 Sesame Street";

    Console.WriteLine($"{name}, {age}, {address}");
}


static void NumberAddition()
{
    Console.WriteLine("Lets add two numbers");
    Console.WriteLine("Please provide the first number");
    int firstNumber = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Please provide the second number");
    int secondNumber = Convert.ToInt32(Console.ReadLine());
    int thirdNumber = firstNumber + secondNumber;
    Console.WriteLine($"The sum of {firstNumber} and {secondNumber} is: {thirdNumber}");
}


static void NumberDivision()
{
    Console.WriteLine("Let's divide two numbers and find the remainder.");
    Console.WriteLine("Please provide the first number");
    int fourthNumber = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Please provide the second number");
    int fifthNumber = Convert.ToInt32(Console.ReadLine());
    int quotient = fourthNumber / fifthNumber;
    int remainder = fourthNumber % fifthNumber;
    Console.WriteLine($"{fourthNumber} divided by {fifthNumber} equals {quotient}. \t\n The remainder of {fourthNumber} divided by {fifthNumber} is {remainder}");
}


static void NumberComparrison()
{
    string? shouldContinue = "yes";

    do
    {
        Console.Clear();
        Console.WriteLine("Let's see if two numbers are equal.");
        Console.WriteLine("Please enter the first number");
        int firstNumber = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Please enter a second number");
        int secondNumber = Convert.ToInt32(Console.ReadLine());

        if (firstNumber == secondNumber)
        {
            Console.WriteLine($"{firstNumber} and {secondNumber} are equal");
        }
        else
        {
            Console.WriteLine($"{firstNumber} and {secondNumber} are not equal");
        }
        Console.WriteLine("Would you like to run this program again? Type 'yes' to contine, 'Quit' to end the program.");
        shouldContinue = Console.ReadLine().ToLower();
    }
    while (shouldContinue == "yes");
}


static void FirstTenNumbers()
{
    int sum = 0;

    Console.WriteLine("The first 10 natural numbers are:");
    for (int i = 1; i < 11; i++)
    {
        Console.Write(i + " ");
        sum += i;
    }
    Console.WriteLine();
    Console.WriteLine($"The Sum is: {sum}");
}


static void BasicCalculator()
{
    string? shouldContinue = "yes";

    do
    {
        Console.Clear();
        Console.WriteLine("Let's perform some basic math.");
        Console.WriteLine("Please enter your first number.");
        int firstNumber = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Please enter your second number.");
        int secondNumber = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Please select the function you wish to perform. \t\n 1 = Addition, 2 = Subtraction, 3 = Multiplication, 4 = Division");
        int function = Convert.ToInt32(Console.ReadLine());
        switch (function)
        {
            case 1:
                Console.WriteLine($"{firstNumber} + {secondNumber} = {firstNumber + secondNumber}");
                break;
            case 2:
                Console.WriteLine($"{firstNumber} - {secondNumber} = {firstNumber - secondNumber}");
                break;
            case 3:
                Console.WriteLine($"{firstNumber} * {secondNumber} = {firstNumber * secondNumber}");
                break;
            case 4:
                Console.WriteLine($"{firstNumber} / {secondNumber} = {firstNumber / secondNumber}");
                break;
        }
        Console.WriteLine("Would you like to run this program again? Type 'yes' to contine, 'Quit' to end the program.");
        shouldContinue = Console.ReadLine().ToLower();
    } while (shouldContinue != "quit");
}
/*//edabit promps
//Return the sum of two numbers
//Create a function that takes two numbers as arguments and return their sum.

static int Sum(int x, int y)
{
    return x + y;
}


//Convert Minutes into Seconds
//Write a function that takes an integer minutes and converts it to seconds.

static int Seconds(int minutes);
{
    return minutes * 60;
}
*/