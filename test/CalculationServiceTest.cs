using app;

namespace test
{
    public class CalculationServiceTest
    {
        [Fact]
        public void Floyd_GetDirectDistanceFrom1PointTo9Point_CorrectDistance()
        {
            var pointNumbers = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }.ToList();
            Program.n = pointNumbers.Count;
            var distanceModels = new[] {
                new Program.DistanceModel(1, 2, 2.75f),
                new Program.DistanceModel(1, 5, 2.04f),
                new Program.DistanceModel(2, 3, 0.63f),
                new Program.DistanceModel(3, 4, 1.4f),
                new Program.DistanceModel(3, 8, 1.75f),
                new Program.DistanceModel(4, 5, 1.51f),
                new Program.DistanceModel(4, 7, 1.49f),
                new Program.DistanceModel(5, 6, 0.73f),
                new Program.DistanceModel(6, 7, 1.98f),
                new Program.DistanceModel(6, 9, 3.5f),
                new Program.DistanceModel(7, 8, 0.37f),
                new Program.DistanceModel(8, 9, 1.25f)
            }.ToList();

            var incidenceAndFloydMatrix = CalculationService.GetIncidenceAndFloydMatrix(distanceModels, pointNumbers, false);
            var directDistances = incidenceAndFloydMatrix.Item1;
            var matrix = incidenceAndFloydMatrix.Item2;

            Assert.Equal(6.269999980926514f, matrix[0, 8]);
        }
    }
}