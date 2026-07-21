using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MiniPlantMonitoringWPF
{
    /// <summary>
    /// Interaction logic for MachineDetailWindow.xaml
    /// </summary>
    public partial class MachineDetailWindow : Window
    {
        public MachineDetailWindow(
            string machineName,
            int temperature,
            string status
            )
        {
            InitializeComponent();

            MachineNameText.Text =
                $"Machine : {machineName}";

            TemperatureText.Text =
                $"Temperature: {temperature}";

            StatusText.Text =
                $"Satus: {status}";
        }

        private void RefreshDashboardButton_Click( object sender, RoutedEventArgs e )
        {
            MachineDetailWindow window =
                new MachineDetailWindow(
                    "HRP-003",
                    1250,
                    "ALARM"
                    );
            window.Show();
        }
    }
}
