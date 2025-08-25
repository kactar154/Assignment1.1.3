Console.WriteLine("Please input 2 numbers.");
int UserInput1 = Convert.ToInt32(Console.ReadLine());
int UserInput2 = Convert.ToInt32(Console.ReadLine());
int Division = UserInput1 / UserInput2;
int Remainder = UserInput1 % Division;
Console.WriteLine($"The first number divided by the second one is {Division} and its remainder is {Remainder}");