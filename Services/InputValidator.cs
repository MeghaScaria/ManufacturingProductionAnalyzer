public class InputValidator
{
    public bool ValidateNumberOfShifts(int numberOfShifts)
    {
        return numberOfShifts > 0;
    }

    public bool ValidateUnitsProduced(int units)
    {
        return units >= 0;
    }
}