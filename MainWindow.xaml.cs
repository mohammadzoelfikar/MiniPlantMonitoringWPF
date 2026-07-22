using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;


namespace MiniPlantMonitoringWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private DispatcherTimer refreshTimer;
        public MainWindow()
        {
            InitializeComponent();
            //LoadDasboard();
            //LoadRecentLog();
            //LoadAlarmRanking();
            //LoadTemperatureStatistics();
            RefreshDashboard();
            refreshTimer =
                new DispatcherTimer();

            refreshTimer.Interval =
                TimeSpan.FromMinutes(2);

            refreshTimer.Tick += RefreshTimer_Tick;
            refreshTimer.Start();
        }

        private void RefreshTimer_Tick(object? sender, EventArgs e)
        {
            RefreshDashboard();
        }

        private void RefreshDashboard()
        {
            LoadCurrentStatus();
            LoadRecentLog();
            LoadAlarmRanking();
            LoadTemperatureStatistics();

            LatestRefreshText.Text =
                "Last Refresh: " +
                DateTime.Now.ToString("HH:mm:ss");
        }

        private void LoadCurrentStatus()
        {
            List<MachineCurrentStatus> current =
                DatabaseHelper.GetMachineStatus();

            CurrentStatusGrid.ItemsSource = current;

            int activeAlarms =
                current.Count(x => x.Status == "ALARM");

            ActiveAlarmText.Text = 
                activeAlarms.ToString();

            MachineTemperatureStatistic HighestTemp = 
                DatabaseHelper.GetHighestTemperature();

            DashboardHighestTempText.Text = 
                HighestTemp.HighestTemperature + " °C";

            int runningMachines = 
                current.Count(x => x.Status == "NORMAL");

            DashBoardRunningMachine.Text =
                runningMachines.ToString();
        }

        private void RefreshDashbroadButton_Click(Object sender, RoutedEventArgs e)
        {
            RefreshDashboard();
            //MachineDetailWindow window =
            //    new MachineDetailWindow(
            //        "HRP-003",
            //        1250,
            //        "ALARM");

            //window.Show();
        }

        private void CurrentStatusGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //MachineCurrentStatus selectedMachine = (MachineCurrentStatus)CurrentStatusGrid.SelectedItem;

            if (CurrentStatusGrid.SelectedItem
                is MachineCurrentStatus selectedMachine)
            {
                MachineDetailWindow window =
                    new MachineDetailWindow(
                        selectedMachine.MachineName,
                        selectedMachine.Temperature,
                        selectedMachine.Status
                        );
                window.Show();

            }
            //MessageBox.Show("Detected");

        }

        //private void LoadDasboard()
        //{
        //    MachineAlarmStatistic mostAlarm =
        //        DatabaseHelper.GetMostAlarmMachine();

        //    MostAlarmValueText.Text =
        //        "Most Alarm: " +
        //        mostAlarm.MachineName +
        //        " | " +
        //        mostAlarm.AlarmCount;

        //    MachineAlarmStatistic leastAlarm = 
        //        DatabaseHelper.GetLeastAlarmMachine();

        //    LeastAlarmText.Text = 
        //        "Least Alarm: " +
        //        leastAlarm.MachineName + 
        //        " | " + 
        //        leastAlarm.AlarmCount;

        //    MachineTemperatureStatistic highestTemperature =
        //        DatabaseHelper.GetHighestTemperature();
        //    HighestTempText.Text =
        //       "Highest Temperature: " +
        //       highestTemperature.MachineName +
        //        " | " +
        //        highestTemperature.HighestTemperature;

        //    MachineTemperatureStatistic LowestTemperature =
        //        DatabaseHelper.GetLowTemperature();
        //    LowestTempText.Text =
        //        "Highest Temperature: " + 
        //        LowestTemperature.MachineName +
        //        " | " +
        //        LowestTemperature.LowestTemperature;

        //}

        private void LoadRecentLog()
        {
            List<MachineLog> logs = 
                DatabaseHelper.GetRecentLog();

            RecentLogsGrid.ItemsSource = logs;
        }

        private void LoadAlarmRanking()
        {
            List<MachineAlarmStatistic> alarmRankMachines =
                DatabaseHelper.GetAlarmRankMachine();

            AlarmRankGrid.ItemsSource = alarmRankMachines;
        }

        private void LoadTemperatureStatistics()
        {
            List<MachineTemperatureStatistic> statistics
                = DatabaseHelper.GetTemperatureStatistics();

            TemperatureGrid.ItemsSource = statistics;
        }

        //private void LoadCurrentStatus()
        //{
        //    List<MachineCurrentStatus> Current =
        //        DatabaseHelper.GetMachineStatus();
        //    CurrentStatusGrid.ItemsSource = Current;

        //    int activeAlarms =
        //        Current.Count(x => x.Status == "ALARM");

        //    if (activeAlarms == 0)
        //    {
        //        PlantStatusText.Text = "NORMAL";
        //        PlantStatusText.Foreground = Brushes.Green;
        //    }
        //    else if (activeAlarms <= 2)
        //    {
        //        PlantStatusText.Text = "WARNING";
        //        PlantStatusText.Foreground = Brushes.Orange;
        //    }
        //    else
        //    {
        //        PlantStatusText.Text = "CRITICAL";
        //        PlantStatusText.Foreground = Brushes.Red;
        //    }
        //    //PlantStatusText.Text = "NORMAL";

        //}



        //private void LoadLogsButton_Click(Object sender, RoutedEventArgs e)
        //{
        //    List<MachineLog> logs =
        //        DatabaseHelper.GetRecentLog();

        //    MessageBox.Show(logs.Count.ToString());
        //    RecentLogsGrid.ItemsSource = logs;
        //}

        //private void LoadAlarmRankingButton_Click(Object sender, RoutedEventArgs e)
        //{
        //    List<MachineAlarmStatistic> AlarmRankMachines =
        //        DatabaseHelper.GetAlarmRankMachine();

        //    MessageBox.Show(AlarmRankMachines.Count.ToString());
        //    AlarmRankGrid.ItemsSource = AlarmRankMachines;
        //}


        private void RecentLogsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}

