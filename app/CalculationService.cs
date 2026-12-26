using static app.Program;

namespace app
{
    public class CalculationService
    {

        /* Реализация алгоритма Флойда для поиска кратчайших путей во взвешенном графе.
        * Входные данные:      а - матрица инцидентности взвешенного графа
        * Выходные данные:     симметричная матрица кратчайших расстояний между парами вершин
        * "Внешние" данные:    n - количество узлов графа
        */
        private static double[,] Floyd(double[,] a)
        {
            double[,] d = new double[n, n];
            d = (double[,])a.Clone();
            for (int i = 1; i <= n; i++)
                for (int j = 0; j <= n - 1; j++)
                    for (int k = 0; k <= n - 1; k++)
                        if (d[j, k] > d[j, i - 1] + d[i - 1, k])
                            d[j, k] = d[j, i - 1] + d[i - 1, k];
            return d;
        }

        private static double[,] BuildIncidenceMatrix(
            List<DistanceModel> distances,
            List<int> pointNumbers,
            bool isDirected)
        {
            var count = pointNumbers.Count;
            var matrix = new double[count, count];

            for (var i = 0; i < count; i++)
            {
                for (int j = 0; j < count; j++)
                    matrix[i, j] = i == j ? 0 : double.PositiveInfinity;
            }

            foreach (DistanceModel distance in distances)
            {
                var from = pointNumbers.IndexOf(distance.From);
                var to = pointNumbers.IndexOf(distance.To);

                matrix[from, to] = distance.Weight;

                if (!isDirected)
                    matrix[to, from] = distance.Weight;
            }

            return matrix;
        }

        public static (double[,], double[,]) GetIncidenceAndFloydMatrix(List<DistanceModel> distances,
            List<int> pointNumbers,
            bool isDirected)
        {
            var directDistances = BuildIncidenceMatrix(distances, pointNumbers, false);

            return (directDistances, Floyd(directDistances));
        }

        public static List<int> BuildPath(
            double[,] directDistances,
            double[,] shortestDistances,
            int start,
            int end,
            List<int> pointNumbers)
        {
            var path = new List<int> { pointNumbers[start] };
            var visited = new bool[pointNumbers.Count];
            visited[start] = true;

            var current = start;

            while (current != end)
            {
                var next = -1;

                for (int i = 0; i < pointNumbers.Count; i++)
                {
                    if (visited[i] || double.IsPositiveInfinity(directDistances[current, i]))
                        continue;

                    var distanceThroughI =
                        directDistances[current, i] + shortestDistances[i, end];

                    if (Math.Abs(distanceThroughI - shortestDistances[current, end]) < 0.000001)
                    {
                        next = i;
                        break;
                    }
                }

                if (next == -1)
                    return new List<int>();

                current = next;
                visited[current] = true;
                path.Add(pointNumbers[current]);
            }

            return path;
        }

    }
}
