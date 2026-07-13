using System.Dynamic;


    //objects

    public class MachineLog
    {
    public int Id { get; set; }
    public string MachineName { get; set; } = "";
        public int Temperature { get; set; }
        public int Pressure { get; set; }
        public DateTime LogTime { get; set; }
    }

    //MachineLog.cs exists because each row 
    //returned from the database should become an object inside C#.
