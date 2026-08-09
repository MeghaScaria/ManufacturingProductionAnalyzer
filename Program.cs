using System;

public class Program
{
    public static void Main(string[] args)
    {
        Menu menu = new Menu();
        InputHandler inputHandler = new InputHandler();
        ProductionAnalyzer analyzer = new ProductionAnalyzer();

        ProductionData? productionData = null;
        ProductionSummary? summary = null;

        bool running = true;

        while (running)
        {
            Console.Clear();

            menu.DisplayMenu();

            Console.Write("\nEnter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("\nPlease enter a valid menu choice.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                continue;
            }

            switch (choice)
            {
                case 1:

                    Console.Clear();

                    Console.WriteLine("============================================");
                    Console.WriteLine("         ENTER PRODUCTION DATA");
                    Console.WriteLine("============================================\n");

                    productionData = new ProductionData();

                    productionData.ProductionLine =
                        inputHandler.GetProductionLineName();

                    productionData.NumberOfShifts =
                        inputHandler.GetNumberOfShifts();

                    for (int i = 0; i < productionData.NumberOfShifts; i++)
                    {
                        int units =
                            inputHandler.GetUnitsProduced(i + 1);

                        productionData.UnitsProduced.Add(units);
                    }

                    summary =
                        analyzer.AnalyzeProduction(productionData);

                    Console.WriteLine("\nProduction data entered successfully.");

                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();

                    break;

                case 2:

                    Console.Clear();

                    if (productionData == null || summary == null)
                    {
                        Console.WriteLine("No production data available.");
                    }
                    else
                    {
                        Console.WriteLine("============================================");
                        Console.WriteLine("          PRODUCTION SUMMARY");
                        Console.WriteLine("============================================\n");

                        Console.WriteLine(
                            $"Production Line          : {productionData.ProductionLine}");

                        Console.WriteLine(
                            $"Total Production         : {summary.TotalProduction}");

                        Console.WriteLine(
                            $"Average Production       : {summary.AverageProduction:F2}");

                        Console.WriteLine(
                            $"Highest Production       : {summary.HighestProduction}");

                        Console.WriteLine(
                            $"Lowest Production        : {summary.LowestProduction}");

                        Console.WriteLine(
                            $"Highest Production Shift : {string.Join(", ", summary.HighestProductionShifts)}");

                        Console.WriteLine("\n============================================");
                    }

                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();

                    break;

                case 3:

                    Console.Clear();

                    productionData = null;
                    summary = null;

                    Console.WriteLine("Production data reset successfully.");

                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();

                    break;


                case 4:

                    Console.Clear();

                    Console.WriteLine("============================================");
                    Console.WriteLine(" Thank you for using Production Analyzer!");
                    Console.WriteLine("============================================");

                    running = false;

                    break;


                default:

                    Console.WriteLine("\nInvalid menu choice.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();

                    break;
            }
        }
    }
}