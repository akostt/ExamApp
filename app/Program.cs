namespace app
{
    public static class Program
    {
        public static int n;

        public static void Main(string[] args)
        {
            var pointNumbers = new List<int>();
            var distanceModels = new List<DistanceModel>();
            Console.WriteLine("Введите номера точек, пустую строку чтобы закончить: ");
            while (true)
            {
                var pointNumber = ConsoleHelper.ReadPositiveInt();
                if (pointNumber.Item1)
                {
                    break;
                }
                if (!pointNumbers.Contains(pointNumber.Item2))
                {
                    pointNumbers.Add(pointNumber.Item2);
                    continue;
                }
                Console.WriteLine("Вы ввели повторяющийся номер, он не будет учтён");
            }
            Console.WriteLine($"Количество точек: {pointNumbers.Count}");
            n = pointNumbers.Count;
            Console.WriteLine("Ввод расстояния между парами точек");
            while (true)
            {
                Console.WriteLine("Введите номер точки 1: ");
                var point1 = ConsoleHelper.ReadPositiveInt().Item2;
                if (!pointNumbers.Contains(point1))
                {
                    Console.WriteLine("Вы не заносили данную точку");
                    continue;
                }
                Console.WriteLine("Введите номер точки 2: ");
                var point2 = ConsoleHelper.ReadPositiveInt().Item2;
                if (!pointNumbers.Contains(point2))
                {
                    Console.WriteLine("Вы не заносили данную точку");
                    continue;
                }
                if (distanceModels.FirstOrDefault(item => item.From == point1 && item.To == point2) != null)
                {
                    Console.WriteLine("Расстояние для этой пары точек уже введено");
                    continue;
                }
                Console.WriteLine("Введите расстояние (км): ");
                var distance = ConsoleHelper.ReadPositiveFloat();
                distanceModels.Add(new DistanceModel(point1, point2, distance));
                Console.WriteLine("Продолжить ввод? Введите нет чтобы прекратить.");
                if (Console.ReadLine() == "нет")
                    break;
            }
            Console.WriteLine($"Количество записей о расстояниях: {distanceModels.Count}");

            var incidenceAndFloydMatrix = CalculationService.GetIncidenceAndFloydMatrix(distanceModels, pointNumbers, false);

            var directDistances = incidenceAndFloydMatrix.Item1;

            var matrix = incidenceAndFloydMatrix.Item2;

            while (true)
            {
                Console.WriteLine("Введите точку, откуда искать путь:");
                var point1 = ConsoleHelper.ReadPositiveInt().Item2;

                Console.WriteLine("Введите точку, куда искать путь:");
                var point2 = ConsoleHelper.ReadPositiveInt().Item2;

                if (!pointNumbers.Contains(point1) || !pointNumbers.Contains(point2))
                {
                    Console.WriteLine("Такой точки нет в списке.");
                    return;
                }

                var fromIndex = pointNumbers.IndexOf(point1);
                var toIndex = pointNumbers.IndexOf(point2);

                if (double.IsPositiveInfinity(matrix[fromIndex, toIndex]))
                {
                    Console.WriteLine($"Пути из точки {point1} в точку {point2} нет.");
                }
                else
                {
                    var path = CalculationService.BuildPath(
                        directDistances,
                        matrix,
                        fromIndex,
                        toIndex,
                        pointNumbers);

                    Console.WriteLine($"Кратчайшее расстояние: {matrix[fromIndex, toIndex]} км");
                    Console.WriteLine("Маршрут: " + string.Join(" -> ", path));
                }
            }
        }



        public record DistanceModel(int From, int To, float Weight);
    }
}