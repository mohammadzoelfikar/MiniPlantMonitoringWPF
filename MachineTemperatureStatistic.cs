using System.Dynamic;

public class MachineTemperatureStatistic
{
    //objects

    public string MachineName = "";
    public int HighestTemperature;
    public int AverageTemperature;
    public int LowestTemperature;


    //MachineLog.cs exists because each row 
    //returned from the database should become an object inside C#.
}
