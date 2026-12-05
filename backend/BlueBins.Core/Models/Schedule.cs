
using System.Text.Json.Serialization;

public class Schedule
{
    public int Id { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Frequency Frequency { get; private set; }
    // Could be day of week or day of month depending on frequency 
    public int Day { get; private set; }

    public Schedule(Frequency frequency, int day)
    {
        if ((frequency == Frequency.Weekly ||
        frequency == Frequency.Biweekly) &&
        !Enum.IsDefined(typeof(DayOfWeek), day))
        {
            throw new InvalidDataException($"Day must be between 0-5 for frequency {frequency}");
        }

        Day = day;
        Frequency = frequency;
    }
    /*
       In the future you can add the ability
       for the schedule start date to be different from booking date,
       and in that case, it's just a matter of replacing the booking start date
       with the schedule date. The Schedule table does not need to change.
       */

    public Schedule(Frequency frequency, DateOnly bookingDate)
    {
        if (frequency == Frequency.Monthly)
        {
            Day = bookingDate.Day;
        }
        else
        {
            Day = (int)bookingDate.DayOfWeek;
        }
        Frequency = frequency;
    }
}
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Frequency
{
    Weekly = 0,
    Biweekly = 1,
    Monthly = 2
}
