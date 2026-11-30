namespace CityBike.Core;

public class AgeValidator
{
    public const int AdultAge = 18;

    public bool IsAdult(DateOnly birthDate, DateOnly today)
    {
        DateOnly adultDate = birthDate.AddYears(AdultAge);

        return today >= adultDate;
    }
}
