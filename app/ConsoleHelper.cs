namespace app
{
    internal static class ConsoleHelper
    {
        public static (bool, int) ReadPositiveInt()
        {
            while (true)
            {
                var readedString = Console.ReadLine();
                if (string.IsNullOrEmpty(readedString))
                    return (true, 0);
                if(readedString.ToLower() == "q")
                    Environment.Exit(0);
                if (!int.TryParse(readedString, out var value))
                {
                    Console.WriteLine("Введите положительное целочисленное число.");
                    continue;
                }

                if (value < 1)
                {
                    Console.WriteLine("Введите положительное число");
                    continue;
                }
                return (false, value);
            }
        }

        public static float ReadPositiveFloat()
        {
            while (true)
            {
                if (!float.TryParse(Console.ReadLine(), out var value))
                {
                    Console.WriteLine("Введите положительное число.");
                    continue;
                }

                if (value <= 0)
                {
                    Console.WriteLine("Введите положительное число");
                    continue;
                }
                return value;
            }
        }
    }
}
