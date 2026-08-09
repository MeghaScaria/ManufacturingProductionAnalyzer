public class ProductionData
{
    public string ProductionLine { get; set; } = "";
    public int NumberOfShifts { get; set; }
    public List<int> UnitsProduced { get; set; } = new List<int>();
}