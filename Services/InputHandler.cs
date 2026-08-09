public class InputHandler
{
    private InputValidator validator = new InputValidator();

    public string GetProductionLineName()
    {
        while (true)
        {
            Console.Write("Enter Production Line Name: ");

            string input = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input;
            }

            Console.WriteLine("Production Line Name cannot be empty.\n");
        }
    }

    public int GetNumberOfShifts()
    {
        while (true)
        {
            Console.Write("Enter Number of Shifts: ");

            if (!int.TryParse(Console.ReadLine(), out int shifts))
            {
                Console.WriteLine("Please enter a valid number.\n");
                continue;
            }

            if (!validator.ValidateNumberOfShifts(shifts))
            {
                Console.WriteLine("Number of shifts must be greater than zero.\n");
                continue;
            }

            return shifts;
        }
    }

    public int GetUnitsProduced(int shiftNumber)
    {
        while (true)
        {
            Console.Write($"Enter Units Produced for Shift {shiftNumber}: ");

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

            return units;
        }
    }
}