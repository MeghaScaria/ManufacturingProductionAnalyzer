using System;

public class Program
{
    public static void Main(string[] args)
    {
        Menu menu = new Menu();
        InputValidator validator = new InputValidator();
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

                    // Production Line Name
                    while (true)
                    {
                        Console.Write("Enter Production Line Name: ");

                        string lineName = Console.ReadLine() ?? "";

                        if (!string.IsNullOrWhiteSpace(lineName))
                        {
                            productionData.ProductionLine = lineName;
                            break;
                        }

                        Console.WriteLine("Production Line Name cannot be empty.\n");
                    }

                    // Number of Shifts
                    while (true)
                    {
                        Console.Write("Enter Number of Shifts: ");

                        if (!int.TryParse(Console.ReadLine(), out int numberOfShifts))
                        {
                            Console.WriteLine("Please enter a valid number.\n");
                            continue;
                        }

                        if (!validator.ValidateNumberOfShifts(numberOfShifts))
                        {
                            Console.WriteLine("Number of shifts must be greater than zero.\n");
                            continue;
                        }

                        productionData.NumberOfShifts = numberOfShifts;
                        break;
                    }

                    // Units Produced for Each Shift
                    for (int i = 0; i < productionData.NumberOfShifts; i++)
                    {
                        while (true)
                        {
                            Console.Write($"Enter Units Produced for Shift {i + 1}: ");

                            if (!int.TryParse(Console.ReadLine(), out int units))
                            {
                                Console.WriteLine("Please enter a valid number.\n");
                                continue;
                            }

                            if (!validator.ValidateUnitsProduced(units))
                            {
                                Console.WriteLine("Units produced cannot be negative.\n");
                                continue;
                            }

                            productionData.UnitsProduced.Add(units);
                            break;
                        }
                    }

                    summary = analyzer.AnalyzeProduction(productionData);

                    Console.WriteLine("\nProduction data entered successfully.");
                    Console.WriteLine("Press any key to continue...");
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
                            $"Production Line       : {productionData.ProductionLine}");

                        Console.WriteLine(
                            $"Total Production      : {summary.TotalProduction}");

                        Console.WriteLine(
                            $"Average Production    : {summary.AverageProduction:F2}");

                        Console.WriteLine(
                            $"Highest Production    : {summary.HighestProduction}");

                        Console.WriteLine(
                            $"Lowest Production     : {summary.LowestProduction}");

                        Console.WriteLine(
                            $"Highest Production Shift : {summary.HighestProductionShift}");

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