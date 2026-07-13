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


namespace MiniPlantMonitoringWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoadLogsButton_Click(Object sender, RoutedEventArgs e)
        {
            List<MachineLog> logs =
                DatabaseHelper.GetRecentLog();

            MessageBox.Show(logs.Count.ToString());
            RecentLogsGrid.ItemsSource = logs;
        }

        private void LoadAlarmRankingButton_Click(Object sender, RoutedEventArgs e)
        {
            List<MachineAlarmStatistic> AlarmRankMachines =
                DatabaseHelper.GetAlarmRankMachine();

            MessageBox.Show(AlarmRankMachines.Count.ToString());
            AlarmRankGrid.ItemsSource = AlarmRankMachines;
        }

        private void RecentLogsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}

