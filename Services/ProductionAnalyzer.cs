public class ProductionAnalyzer
{
    public ProductionSummary AnalyzeProduction(ProductionData productionData)
    {
        ProductionSummary summary = new ProductionSummary();

        int total = 0;

        foreach (int units in productionData.UnitsProduced)
        {
            total += units;
        }

        summary.TotalProduction = total;

        summary.AverageProduction =
            (double)total / productionData.NumberOfShifts;

        int highest = productionData.UnitsProduced[0];
        int lowest = productionData.UnitsProduced[0];

        foreach (int units in productionData.UnitsProduced)
        {
            if (units > highest)
            {
                highest = units;
            }

            if (units < lowest)
            {
                lowest = units;
            }
        }

        summary.HighestProduction = highest;
        summary.LowestProduction = lowest;

        for (int i = 0; i < productionData.UnitsProduced.Count; i++)
        {
            if (productionData.UnitsProduced[i] == highest)
            {
                summary.HighestProductionShifts.Add(i + 1);
            }
        }

        return summary;
    }
}