using Microsoft.Data.SqlClient;
using System.Dynamic;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

public static class DatabaseHelper
{
    public static void SaveMachineLog(
        string machineName,
        int temperature,
        int pressure)
    {
     string connectionString =
        @"Server=localhost;
        Database=MiniPlantMonitoring;
        Integrated Security=True;
        TrustServerCertificate=True;";


        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        string query =
                @"INSERT INTO MachineLog
        (
            MachineName,
            Temperature,
            Pressure,
            LogTime
        )
        VALUES
        (
            @MachineName,
            @Temperature,
            @Pressure,
            GETDATE()
        )";

        using SqlCommand command = new SqlCommand(query, connection);


        command.Parameters.AddWithValue(
                    "@MachineName",
                    machineName);

        command.Parameters.AddWithValue(
            "@Temperature",
            temperature);

        command.Parameters.AddWithValue(
            "@Pressure",
            pressure);

        command.ExecuteNonQuery();
    }
    //GET LOG
    public static List<MachineLog> GetRecentLog()
    {
        List<MachineLog> logs = new List<MachineLog>();

        string connectionString = 
        @"Server=localhost;
        Database=MiniPlantMonitoring;
        Integrated Security=True;
        TrustServerCertificate=True;";

        using SqlConnection connection =
                new SqlConnection(connectionString);
        connection.Open();

        string query =
        @"SELECT TOP 10
        Id,
        MachineName,
        Temperature,
        Pressure,
        LogTime
      FROM MachineLog
      ORDER BY Id DESC";

        using SqlCommand command = 
            new SqlCommand(query, connection);

        using SqlDataReader reader =
            command.ExecuteReader();
        while (reader.Read())
        {
            MachineLog log = new MachineLog();
            log.Id = Convert.ToInt32(reader["Id"]);
            log.MachineName = reader["MachineName"].ToString() ?? "";
            log.Temperature = Convert.ToInt32(reader["Temperature"]);
            log.Pressure = Convert.ToInt32(reader["Pressure"]);
            log.LogTime = Convert.ToDateTime(reader["LogTime"]);

            logs.Add(log);
        }
        return logs;
    }

    //Get Highest Temperature
    public static List<MachineTemperatureStatistic> GetHighestTemperaturePerMachine()
    {
        List<MachineTemperatureStatistic> records = new List<MachineTemperatureStatistic>();

        string connectionString =
        @"Server=localhost;
        Database=MiniPlantMonitoring;
        Integrated Security=True;
        TrustServerCertificate=True;";

        using SqlConnection connection =
        new SqlConnection(connectionString);
        connection.Open();

        string query =
       @"SELECT
	    MachineName,
	    MAX(Temperature) as HighestTemp
        FROM MachineLog
        GROUP BY MachineName
        ORDER BY MachineName";

        using SqlCommand command =
                new SqlCommand(query, connection);

        using SqlDataReader reader =
          command.ExecuteReader();

        while (reader.Read())
        {
            MachineTemperatureStatistic record =
                new MachineTemperatureStatistic();
            record.MachineName = 
                reader["MachineName"].ToString() ?? "";
            record.HighestTemperature =
                Convert.ToInt32(reader["HighestTemp"]);
            records.Add(record);
        }
        return records;
    }

    public static List<MachineTemperatureStatistic> GetAverageTemperaturePerMachine()
    {
        List<MachineTemperatureStatistic> averages = 
            new List<MachineTemperatureStatistic>();

        string connectionString =
        @"Server=localhost;
        Database=MiniPlantMonitoring;
        Integrated Security=True;
        TrustServerCertificate=True;";

        using SqlConnection connection =
        new SqlConnection(connectionString);
        connection.Open();

        string query =
       @"select
	    MachineName,
	    AVG(Temperature) as AvgTemp
        from MachineLog
        Group by MachineName";

        using SqlCommand command =
                new SqlCommand(query, connection);

        using SqlDataReader reader =
          command.ExecuteReader();

        while (reader.Read())
        {
            MachineTemperatureStatistic average =
                new MachineTemperatureStatistic();
            average.MachineName =
                reader["MachineName"].ToString() ?? "";
            average.AverageTemperature =
                Convert.ToInt32(reader["AvgTemp"]);
            averages.Add(average);
        }
        return averages;
    }
    public static List<MachineAlarmStatistic> GetAlarmCountPerMachine()
    {
        List<MachineAlarmStatistic> alarms = 
            new List<MachineAlarmStatistic>();

        string connectionString =
            @"Server=localhost;
              Database=MiniPlantMonitoring;
              Integrated Security=True;
              TrustServerCertificate=True";

        using SqlConnection connection = 
            new SqlConnection(connectionString);
        connection.Open();

        string query =
            @"SELECT
	        MachineName,
	        COUNT(*) AS AlarmCount
            FROM MachineLog
            WHERE Temperature > 1000
            GROUP BY MachineName
            ORDER BY MachineName";

        using SqlCommand command = 
            new SqlCommand(query, connection);
        using SqlDataReader reader = 
            command.ExecuteReader();

        while(reader.Read())
        {
            MachineAlarmStatistic alarm = 
                new MachineAlarmStatistic();
            alarm.MachineName =
                reader["MachineName"].ToString() ?? "";
            alarm.AlarmCount =
                Convert.ToInt32(reader["AlarmCount"]);
            alarms.Add(alarm);
        }
        return alarms;
    }

    public static MachineAlarmStatistic GetMostAlarmMachine()
    {
        
            MachineAlarmStatistic MostAlarmMachine = 
                new MachineAlarmStatistic();

            string connectionString =
                @"Server=localhost;
              Database=MiniPlantMonitoring;
              Integrated Security=True;
              TrustServerCertificate=True
                 ";

            using SqlConnection connection =
             new SqlConnection(connectionString);
            connection.Open();

            string query =
            @"SELECT TOP 1
              MachineName,
              COUNT(*) AS AlarmCount
              FROM MachineLog
              WHERE Temperature > 1000
              GROUP BY MachineName
              ORDER BY AlarmCount DESC";

            using SqlCommand command =
                new SqlCommand(query, connection);
            using SqlDataReader reader =
                command.ExecuteReader();


            while (reader.Read())
            {
            //MachineAlarmStatistic most =
            //    new MachineAlarmStatistic();
            MostAlarmMachine.MachineName =
                    reader["MachineName"].ToString() ?? "";
            MostAlarmMachine.AlarmCount =
                    Convert.ToInt32(reader["AlarmCount"]);
            }
            return MostAlarmMachine;
    }

    public static MachineAlarmStatistic GetLeastAlarmMachine()
    {

        MachineAlarmStatistic LeastAlarmMachine =
            new MachineAlarmStatistic();

        string connectionString =
            @"Server=localhost;
              Database=MiniPlantMonitoring;
              Integrated Security=True;
              TrustServerCertificate=True
                 ";

        using SqlConnection connection =
         new SqlConnection(connectionString);
        connection.Open();

        string query =
        @"SELECT TOP 1
              MachineName,
              COUNT(*) AS AlarmCount
              FROM MachineLog
              WHERE Temperature < 1000
              GROUP BY MachineName
              ORDER BY AlarmCount DESC";

        using SqlCommand command =
            new SqlCommand(query, connection);
        using SqlDataReader reader =
            command.ExecuteReader();


        while (reader.Read())
        {
            //MachineAlarmStatistic most =
            //    new MachineAlarmStatistic();
            LeastAlarmMachine.MachineName =
                    reader["MachineName"].ToString() ?? "";
            LeastAlarmMachine.AlarmCount =
                    Convert.ToInt32(reader["AlarmCount"]);
        }
        return LeastAlarmMachine;
    }

    public static MachineTemperatureStatistic GetLowTemperature()
    {
        MachineTemperatureStatistic LowTemperature = 
            new MachineTemperatureStatistic();

        string connectionString =
            @"Server=localhost;
              Database=MiniPlantMonitoring;
              Integrated Security=True;
              TrustServerCertificate=True";

        using SqlConnection Connection =
            new SqlConnection(connectionString);
        Connection.Open();

        string query =
            @"SELECT TOP 1
                MachineName,
                MIN(Temperature) as LowestTemperature
                FROM MachineLog
                GROUP BY MachineName
                ORDER BY LowestTemperature ASC";

        using SqlCommand command = 
            new SqlCommand(query, Connection);
        using SqlDataReader reader =
            command.ExecuteReader();

        while (reader.Read())
        {
            //MachineAlarmStatistic most =
            //    new MachineAlarmStatistic();
            LowTemperature.MachineName =
                    reader["MachineName"].ToString() ?? "";
            LowTemperature.LowestTemperature =
                    Convert.ToInt32(reader["LowestTemperature"]);
        }
        return LowTemperature;
    }

    public static MachineTemperatureStatistic GetHighestTemperature()
    {
        MachineTemperatureStatistic HighTemperature =
            new MachineTemperatureStatistic();

        string connectionString =
            @"Server=localhost;
              Database=MiniPlantMonitoring;
              Integrated Security=True;
              TrustServerCertificate=True";

        using SqlConnection Connection =
            new SqlConnection(connectionString);
        Connection.Open();

        string query =
            @"SELECT TOP 1
                MachineName,
                MAX(Temperature) as HighestTemperature
                FROM MachineLog
                GROUP BY MachineName
                ORDER BY HighestTemperature DESC";

        using SqlCommand command =
            new SqlCommand(query, Connection);
        using SqlDataReader reader =
            command.ExecuteReader();

        while (reader.Read())
        {
            HighTemperature.MachineName =
                    reader["MachineName"].ToString() ?? "";
            HighTemperature.HighestTemperature =
                    Convert.ToInt32(reader["HighestTemperature"]);
        }
        return HighTemperature;
    }

    public static List<MachineAlarmStatistic> GetAlarmRankMachine()
    {
        List<MachineAlarmStatistic> AlarmRankMachines = 
            new List<MachineAlarmStatistic>();

        string connectionString =
            @"Server=localhost;
              Database=MiniPlantMonitoring;
              Integrated Security=True;
              TrustServerCertificate=True
                 ";

        using SqlConnection connection =
         new SqlConnection(connectionString);
        connection.Open();

        string query =
        @"SELECT
        MachineName,
        COUNT(*) AS AlarmCount
        FROM MachineLog
        WHERE Temperature > 1000
        GROUP BY MachineName
        ORDER BY AlarmCount DESC";

        using SqlCommand command =
            new SqlCommand(query, connection);
        using SqlDataReader reader =
            command.ExecuteReader();
        while (reader.Read())
        {
            //MachineAlarmStatistic most =
            //    new MachineAlarmStatistic();
            MachineAlarmStatistic AlarmRankMachine =
                new MachineAlarmStatistic();
            AlarmRankMachine.MachineName =
                    reader["MachineName"].ToString() ?? "";
            AlarmRankMachine.AlarmCount =
                    Convert.ToInt32(reader["AlarmCount"]);
            AlarmRankMachines.Add(AlarmRankMachine);
        }
        return AlarmRankMachines;
    }

    public static List<MachineTemperatureStatistic> GetTemperatureStatistics()
    {
        List<MachineTemperatureStatistic> statistics = 
            new List<MachineTemperatureStatistic>();

        string connectionString =
        @"Server=localhost;
        Database=MiniPlantMonitoring;
        Integrated Security=True;
        TrustServerCertificate=True;";

        using SqlConnection connection =
        new SqlConnection(connectionString);
        connection.Open();

        string query =
       @"SELECT
	    MachineName,
	    MAX(Temperature) as HighestTemperature,
        AVG(Temperature) as AverageTemperature,
        MIN(Temperature) as LowestTemperature
        FROM MachineLog 
        GROUP BY MachineName
        ORDER BY MachineName";

        using SqlCommand command =
                new SqlCommand(query, connection);

        using SqlDataReader reader =
          command.ExecuteReader();

        while (reader.Read())
        {
            MachineTemperatureStatistic statistic =
                new MachineTemperatureStatistic();
            statistic.MachineName =
                reader["MachineName"].ToString() ?? "";
            statistic.HighestTemperature =
                Convert.ToInt32(reader["HighestTemperature"]);
            statistic.AverageTemperature =
                Convert.ToInt32(reader["AverageTemperature"]);
            statistic.LowestTemperature =
                Convert.ToInt32(reader["LowestTemperature"]);
            statistics.Add(statistic);
        }
        return statistics;
    }

    public static List<MachineCurrentStatus> GetMachineStatus()
    {
        List<MachineCurrentStatus> Current =
            new List<MachineCurrentStatus>();

        string connectionString =
        @"Server=localhost;
        Database=MiniPlantMonitoring;
        Integrated Security=True;
        TrustServerCertificate=True;";

        using SqlConnection connection =
        new SqlConnection(connectionString);
        connection.Open();

        string query =
       @"SELECT m1.MachineName,
        m1.Temperature
        FROM MachineLog m1
        INNER JOIN
        (
        SELECT MachineName,
           MAX(LogTime) AS LatestLogTime
            FROM MachineLog
            GROUP BY MachineName
        ) m2
        ON m1.MachineName = m2.MachineName
        AND m1.LogTime = m2.LatestLogTime";

        using SqlCommand command =
                new SqlCommand(query, connection);

        using SqlDataReader reader =
          command.ExecuteReader();

        while (reader.Read())
        {
            MachineCurrentStatus Currents =
                new MachineCurrentStatus();
            Currents.MachineName =
                reader["MachineName"].ToString() ?? "";
            Currents.Temperature =
                Convert.ToInt32(reader["Temperature"]);
            Currents.Status =
                Currents.Temperature > 1000
                ? "ALARM"
                : "NORMAL";

            Current.Add(Currents);
        }
        return Current;
    }

}