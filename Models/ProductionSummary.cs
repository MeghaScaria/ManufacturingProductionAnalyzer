public class ProductionSummary
{
    public int TotalProduction { get; set; }
    public double AverageProduction { get; set; }
    public int HighestProduction { get; set; }
    public int LowestProduction { get; set; }
    public List<int> HighestProductionShifts { get; set; } = new List<int>();
}