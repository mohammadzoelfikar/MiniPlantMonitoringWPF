using System.Dynamic;

public class MachineTemperatureStatistic
{
    //objects

    public string MachineName { get; set; } = "";
    public int HighestTemperature { get; set; }
    public int AverageTemperature { get; set; }
    public int LowestTemperature { get; set; }


    //MachineLog.cs exists because each row 
    //returned from the database should become an object inside C#.
}
