using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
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
using System.IO.Ports;
using System.Runtime.Remoting.Contexts;
using System.IO;

namespace KddxGui
{
    public class ViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string _Contorl_Status;
        public string Contorl_Status
        {
            get
            {
                return _Contorl_Status;
            }
            set
            {
                _Contorl_Status = value;
                NotifyPropertyChanged("_Control_Status");
            }
        }

        private string _Fan_Rpm_Value1;
        public string Fan_Rpm_Value1
        {
            get
            {
                return _Fan_Rpm_Value1;
            }
            set
            {
                _Fan_Rpm_Value1 = value;
                NotifyPropertyChanged("Fan_Rpm_Value1");
            }
        }

        private string _Fan_Rpm_Value2;
        public string Fan_Rpm_Value2
        {
            get
            {
                return _Fan_Rpm_Value2;
            }
            set
            {
                _Fan_Rpm_Value2 = value;
                NotifyPropertyChanged("Fan_Rpm_Value2");
            }
        }

        private string _Fan_Rpm_Value3;
        public string Fan_Rpm_Value3
        {
            get
            {
                return _Fan_Rpm_Value3;
            }
            set
            {
                _Fan_Rpm_Value3 = value;
                NotifyPropertyChanged("Fan_Rpm_Value3");
            }
        }

        private string _Fan_Rpm_Value4;
        public string Fan_Rpm_Value4
        {
            get
            {
                return _Fan_Rpm_Value4;
            }
            set
            {
                _Fan_Rpm_Value4 = value;
                NotifyPropertyChanged("Fan_Rpm_Value4");
            }
        }

        private string _Fan_Rpm_Value5;
        public string Fan_Rpm_Value5
        {
            get
            {
                return _Fan_Rpm_Value5;
            }
            set
            {
                _Fan_Rpm_Value5 = value;
                NotifyPropertyChanged("Fan_Rpm_Value5");
            }
        }

        private string _Fan_Rpm_Value6;
        public string Fan_Rpm_Value6
        {
            get
            {
                return _Fan_Rpm_Value6;
            }
            set
            {
                _Fan_Rpm_Value6 = value;
                NotifyPropertyChanged("Fan_Rpm_Value6");
            }
        }

        private string _Fan_Rpm_Value7;
        public string Fan_Rpm_Value7
        {
            get
            {
                return _Fan_Rpm_Value7;
            }
            set
            {
                _Fan_Rpm_Value7 = value;
                NotifyPropertyChanged("Fan_Rpm_Value7");
            }
        }

        private string _Fan_Rpm_Value8;
        public string Fan_Rpm_Value8
        {
            get
            {
                return _Fan_Rpm_Value8;
            }
            set
            {
                _Fan_Rpm_Value8 = value;
                NotifyPropertyChanged("Fan_Rpm_Value8");
            }
        }

        private string _Fan_Rpm_Value9;
        public string Fan_Rpm_Value9
        {
            get
            {
                return _Fan_Rpm_Value9;
            }
            set
            {
                _Fan_Rpm_Value9 = value;
                NotifyPropertyChanged("Fan_Rpm_Value9");
            }
        }

        private string _Fan_Rpm_Value10;
        public string Fan_Rpm_Value10
        {
            get
            {
                return _Fan_Rpm_Value10;
            }
            set
            {
                _Fan_Rpm_Value10 = value;
                NotifyPropertyChanged("Fan_Rpm_Value10");
            }
        }

        private string _Fan_Rpm_Value11;
        public string Fan_Rpm_Value11
        {
            get
            {
                return _Fan_Rpm_Value11;
            }
            set
            {
                _Fan_Rpm_Value11 = value;
                NotifyPropertyChanged("Fan_Rpm_Value11");
            }
        }

        private string _Fan_Rpm_Value12;
        public string Fan_Rpm_Value12
        {
            get
            {
                return _Fan_Rpm_Value12;
            }
            set
            {
                _Fan_Rpm_Value12 = value;
                NotifyPropertyChanged("Fan_Rpm_Value12");
            }
        }

        private string _Fan_Rpm_Value13;
        public string Fan_Rpm_Value13
        {
            get
            {
                return _Fan_Rpm_Value13;
            }
            set
            {
                _Fan_Rpm_Value13 = value;
                NotifyPropertyChanged("Fan_Rpm_Value13");
            }
        }

        private string _Fan_Rpm_Value14;
        public string Fan_Rpm_Value14
        {
            get
            {
                return _Fan_Rpm_Value14;
            }
            set
            {
                _Fan_Rpm_Value14 = value;
                NotifyPropertyChanged("Fan_Rpm_Value14");
            }
        }

        private string _Fan_Rpm_Value15;
        public string Fan_Rpm_Value15
        {
            get
            {
                return _Fan_Rpm_Value15;
            }
            set
            {
                _Fan_Rpm_Value15 = value;
                NotifyPropertyChanged("Fan_Rpm_Value15");
            }
        }

        private string _Fan_Rpm_Value16;
        public string Fan_Rpm_Value16
        {
            get
            {
                return _Fan_Rpm_Value16;
            }
            set
            {
                _Fan_Rpm_Value16 = value;
                NotifyPropertyChanged("Fan_Rpm_Value16");
            }
        }

        private string _ECB_Fan_Rpm_Value1;
        public string ECB_Fan_Rpm_Value1
        {
            get
            {
                return _ECB_Fan_Rpm_Value1;
            }
            set
            {
                _ECB_Fan_Rpm_Value1 = value;
                NotifyPropertyChanged("ECB_Fan_Rpm_Value1");
            }
        }

        private string _ECB_Fan_Rpm_Value2;
        public string ECB_Fan_Rpm_Value2
        {
            get
            {
                return _ECB_Fan_Rpm_Value2;
            }
            set
            {
                _ECB_Fan_Rpm_Value2 = value;
                NotifyPropertyChanged("ECB_Fan_Rpm_Value2");
            }
        }

        private string _Cooler_Flow;
        public string Cooler_Flow
        {
            get
            {
                return _Cooler_Flow;
            }
            set
            {
                _Cooler_Flow = value;
                NotifyPropertyChanged("Cooler_Flow");
            }
        }


        private string _Cool_temp1;
        public string Cool_temp1
        {
            get
            {
                return _Cool_temp1;
            }
            set
            {
                _Cool_temp1 = value;
                NotifyPropertyChanged("Cool_temp1");
            }
        }

        private string _Cool_temp2;
        public string Cool_temp2
        {
            get
            {
                return _Cool_temp2;
            }
            set
            {
                _Cool_temp2 = value;
                NotifyPropertyChanged("Cool_temp2");
            }
        }

        private string _Flow_value1;
        public string Flow_value1
        {
            get
            {
                return _Flow_value1;
            }
            set
            {
                _Flow_value1 = value;
                NotifyPropertyChanged("Flow_value1");
            }
        }

        private string _Flow_value2;
        public string Flow_value2
        {
            get
            {
                return _Flow_value2;
            }
            set
            {
                _Flow_value2 = value;
                NotifyPropertyChanged("Flow_value2");
            }
        }
    }

    public partial class MainWindow : Window
    {
        public ViewModel vm;

        [DllImport("kernel32.dll")]
        private static extern uint GetPrivateProfileString(string section, string key, string defaultValue, StringBuilder returnedString, uint size, string filePath);

        [DllImport("kernel32.dll")]
        private static extern bool WritePrivateProfileString(string section, string key, string value, string filePath);

        // string path = System.IO.Path.Combine(Environment.CurrentDirectory, "config.ini");

        DispatcherTimer timer = new DispatcherTimer();
        DispatcherTimer fill = new DispatcherTimer();

        private SerialPort serialPort;

        byte[] Packet_Status = new byte[7];
        byte[] Fan_Control = new byte[10];
        byte[] Valve_Control = new byte[8];
        byte[] Board_Status = new byte[57];

        byte Valve1_value = 0;
        byte Valve2_value = 0;
        byte Periodic_Transmit = 0;

        public MainWindow()
        {
            InitializeComponent();

            vm = new ViewModel();
            this.DataContext = vm;

            fill.Interval = TimeSpan.FromMilliseconds(1000);

            fill.Tick += Timer_Tick2;

            fill.Start();

            LoadSerialPorts();
        }

        private void SerialPort_DataReceived()
        {
            int[] fan_value = new int[18];
            int bytesRead;

            int Cool_temp1;
            int Cool_temp2;

            int Cool_flow1;
            int Cool_flow2;

            int Valve_value1;
            int Valve_value2;

            while ((bytesRead = serialPort.Read(Board_Status, 0, 57)) > 0)
            {
                if (Board_Status[56] == 0x04)
                {
                    vm.Fan_Rpm_Value1 = ((Board_Status[12] << 8) | (Board_Status[11])).ToString();
                    vm.Fan_Rpm_Value2 = ((Board_Status[14] << 8) | (Board_Status[13])).ToString();
                    vm.Fan_Rpm_Value3 = ((Board_Status[16] << 8) | (Board_Status[15])).ToString();
                    vm.Fan_Rpm_Value4 = ((Board_Status[18] << 8) | (Board_Status[17])).ToString();
                    vm.Fan_Rpm_Value5 = ((Board_Status[20] << 8) | (Board_Status[19])).ToString();
                    vm.Fan_Rpm_Value6 = ((Board_Status[22] << 8) | (Board_Status[21])).ToString();
                    vm.Fan_Rpm_Value7 = ((Board_Status[24] << 8) | (Board_Status[23])).ToString();
                    vm.Fan_Rpm_Value8 = ((Board_Status[26] << 8) | (Board_Status[25])).ToString();
                    vm.Fan_Rpm_Value9 = ((Board_Status[28] << 8) | (Board_Status[27])).ToString();
                    vm.Fan_Rpm_Value10 = ((Board_Status[30] << 8) | (Board_Status[29])).ToString();
                    vm.Fan_Rpm_Value11 = ((Board_Status[32] << 8) | (Board_Status[31])).ToString();
                    vm.Fan_Rpm_Value12 = ((Board_Status[34] << 8) | (Board_Status[33])).ToString();
                    vm.Fan_Rpm_Value13 = ((Board_Status[36] << 8) | (Board_Status[35])).ToString();
                    vm.Fan_Rpm_Value14 = ((Board_Status[38] << 8) | (Board_Status[37])).ToString();
                    vm.Fan_Rpm_Value15 = ((Board_Status[40] << 8) | (Board_Status[39])).ToString();
                    vm.Fan_Rpm_Value16 = ((Board_Status[42] << 8) | (Board_Status[41])).ToString();

                    vm.ECB_Fan_Rpm_Value1 = ((Board_Status[44] << 8) | (Board_Status[43])).ToString();
                    vm.ECB_Fan_Rpm_Value2 = ((Board_Status[46] << 8) | (Board_Status[45])).ToString();

                    vm.Cool_temp1 = (((Board_Status[48] << 8) | (Board_Status[47])) * 0.1).ToString("0.0");
                    vm.Cool_temp2 = (((Board_Status[50] << 8) | (Board_Status[49])) * 0.1).ToString("0.0");

                    vm.Flow_value1 = (((Board_Status[52] << 8) | (Board_Status[51])) * 0.01).ToString("0.00");
                    vm.Flow_value2 = (((Board_Status[54] << 8) | (Board_Status[53])) * 0.01).ToString("0.00");

                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        Rx_Ellipse.Fill = new SolidColorBrush(Colors.Green);
                    }));

                    fan_value[0] = (Board_Status[3] >> 6) & 0x03;
                    fan_value[1] = (Board_Status[3] >> 4) & 0x03;
                    fan_value[2] = (Board_Status[3] >> 2) & 0x03;
                    fan_value[3] = Board_Status[3] & 0x03;

                    fan_value[4] = (Board_Status[4] >> 6) & 0x03;
                    fan_value[5] = (Board_Status[4] >> 4) & 0x03;
                    fan_value[6] = (Board_Status[4] >> 2) & 0x03;
                    fan_value[7] = Board_Status[4] & 0x03;

                    fan_value[8] = (Board_Status[5] >> 6) & 0x03;
                    fan_value[9] = (Board_Status[5] >> 4) & 0x03;
                    fan_value[10] = (Board_Status[5] >> 2) & 0x03;
                    fan_value[11] = Board_Status[5] & 0x03;

                    fan_value[12] = (Board_Status[6] >> 6) & 0x03;
                    fan_value[13] = (Board_Status[6] >> 4) & 0x03;
                    fan_value[14] = (Board_Status[6] >> 2) & 0x03;
                    fan_value[15] = Board_Status[6] & 0x03;

                    fan_value[16] = (Board_Status[7] >> 2) & 0x03;
                    fan_value[17] = Board_Status[7] & 0x3;

                    Cool_temp1 = Board_Status[8] & 0x3;
                    Cool_temp2 = Board_Status[8] >> 2;

                    Cool_flow1 = Board_Status[9] & 0x3;
                    Cool_flow2 = Board_Status[9] >> 2;

                    Valve_value1 = Board_Status[10] & 0x3;
                    Valve_value2 = Board_Status[10] >> 2;

                    Fan_Status1(fan_value[0]);
                    Fan_Status2(fan_value[1]);
                    Fan_Status3(fan_value[2]);
                    Fan_Status4(fan_value[3]);

                    Fan_Status5(fan_value[4]);
                    Fan_Status6(fan_value[5]);
                    Fan_Status7(fan_value[6]);
                    Fan_Status8(fan_value[7]);

                    Fan_Status9(fan_value[8]);
                    Fan_Status10(fan_value[9]);
                    Fan_Status11(fan_value[10]);
                    Fan_Status12(fan_value[11]);

                    Fan_Status13(fan_value[12]);
                    Fan_Status14(fan_value[13]);
                    Fan_Status15(fan_value[14]);
                    Fan_Status16(fan_value[15]);

                    Fan_Status17(fan_value[16]);
                    Fan_Status18(fan_value[17]);

                    Cool_temp_Status1(Cool_temp1);
                    Cool_temp_Status2(Cool_temp2);

                    Cool_flow_Status1(Cool_flow1);
                    Cool_flow_Status2(Cool_flow2);

                    Cool_valve_Status1(Valve_value1);
                    Cool_valve_Status2(Valve_value2);
                }
            }
        }

        private int Cool_valve_Status1(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        valve_status1.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        valve_status1.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        valve_status1.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
            }
            return status;
        }

        private int Cool_valve_Status2(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        valve_status2.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        valve_status2.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        valve_status2.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }

        private int Cool_flow_Status1(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        cool_flow1.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        cool_flow1.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        cool_flow1.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }

        private int Cool_flow_Status2(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        cool_flow2.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        cool_flow2.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        cool_flow2.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }

        private int Cool_temp_Status1(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        cooler_status1.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        cooler_status1.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        cooler_status1.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }

        private int Cool_temp_Status2(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        cooler_status2.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        cooler_status2.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        cooler_status2.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }


        private int Fan_Status1(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan1_status1.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan1_status1.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan1_status1.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }
        private int Fan_Status2(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan1_status2.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan1_status2.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan1_status2.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }
        private int Fan_Status3(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan1_status3.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan1_status3.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan1_status3.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }

        private int Fan_Status4(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan1_status4.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan1_status4.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan1_status4.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }

        private int Fan_Status5(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan2_status1.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan2_status1.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan2_status1.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }
        private int Fan_Status6(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan2_status2.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan2_status2.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan2_status2.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }
        private int Fan_Status7(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan2_status3.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan2_status3.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan2_status3.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }

        private int Fan_Status8(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan2_status4.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan2_status4.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan2_status4.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }

        private int Fan_Status9(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan3_status1.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan3_status1.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan3_status1.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }

        private int Fan_Status10(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan3_status2.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan3_status2.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan3_status2.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }

        private int Fan_Status11(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan3_status3.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan3_status3.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan3_status3.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }

        private int Fan_Status12(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan3_status4.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan3_status4.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan3_status4.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }

        private int Fan_Status13(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan4_status1.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan4_status1.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan4_status1.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }

        private int Fan_Status14(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan4_status2.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan4_status2.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan4_status2.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }

        private int Fan_Status15(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan4_status3.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan4_status3.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan4_status3.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }

        private int Fan_Status16(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan4_status4.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan4_status4.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan4_status4.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }

        private int Fan_Status17(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan5_status1.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan5_status1.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan5_status1.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }

        private int Fan_Status18(int status)
        {
            switch (status)
            {
                case 0:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan5_status2.Background = new SolidColorBrush(Colors.Green);
                    }));
                    break;
                case 1:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan5_status2.Background = new SolidColorBrush(Colors.Red);
                    }));
                    break;
                case 3:
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(() =>
                    {
                        fan5_status2.Background = new SolidColorBrush(Colors.LightGray);
                    }));
                    break;
            }
            return status;
        }


        private void InitTimer()
        {
            // 1초 마다 Tick 됩니다.
            timer.Interval = TimeSpan.FromMilliseconds(2000);

            // Event 특성상 여러 이벤트를 등록시킬 수 있습니다.
            timer.Tick += Timer_Tick;

            timer.Start();
        }

        private void Timer_Fill()
        {
            // 1초 마다 Tick 됩니다.
            fill.Interval = TimeSpan.FromMilliseconds(1000);

            // Event 특성상 여러 이벤트를 등록시킬 수 있습니다.
            fill.Tick += Timer_Tick2;

            fill.Start();
        }

        private void Timer_Tick(object sender, System.EventArgs e)
        {
            byte checksum = 0;

            Packet_Status[0] = 0x1D;
            Packet_Status[1] = 0x41;
            Packet_Status[2] = 0x06;
            Packet_Status[3] = Periodic_Transmit;
            for (int i = 1; i < 4; i++)
            {
                checksum += Packet_Status[i];
            }
            byte Status_Checksum = (byte)((byte)(checksum & 0xff) | 0x80);
            Packet_Status[4] = Status_Checksum;
            Packet_Status[5] = 0x04;

            try
            {
                if (serialPort != null && serialPort.IsOpen)
                {
                    serialPort.Write(Packet_Status, 0, Packet_Status.Length);
                }
                else
                {
                    MessageBox.Show("Serial port is not open. Please connect first.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sending data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            Tx_Ellipse.Fill = new SolidColorBrush(Colors.Red);
            Rx_Ellipse.Fill = new SolidColorBrush(Colors.Green);
        }

        private void Timer_Tick2(object sender, System.EventArgs e)
        {
            Tx_Ellipse.Fill = new SolidColorBrush(Colors.LightGray);
            Rx_Ellipse.Fill = new SolidColorBrush(Colors.LightGray);
        }

        private void Connect_Botton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 선택한 포트로 시리얼 포트 객체를 초기화하고 연결합니다.
                string selectedPort = serialp_port_box.SelectedItem as string;
                if (selectedPort != null)
                {
                    serialPort = new SerialPort(selectedPort, 115200);
                    serialPort.DataBits = 8;
                    serialPort.StopBits = StopBits.One;
                    serialPort.Parity = Parity.None;
                    serialPort.Open();
                    Periodic_Transmit = 0x00;
                    MessageBox.Show("Serial port connected successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Please select a serial port.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                Thread connectThread = new Thread(new ThreadStart(Connect));
                connectThread.IsBackground = true;
                connectThread.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error connecting to serial port: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public string str2hex(string strData)
        {
            string resultHex = string.Empty;
            byte[] arr_byteStr = Encoding.Default.GetBytes(strData);

            foreach (byte byteStr in arr_byteStr)
                resultHex += string.Format("{0:X2}", byteStr);

            return resultHex;
        }

        private byte[] StringToByte(string str)
        {
            byte[] StrByte = Encoding.UTF8.GetBytes(str);
            return StrByte;
        }

        public static byte[] HexToByte(string hex)
        {
            byte[] convert = new byte[hex.Length / 2];

            int length = convert.Length;
            for (int i = 0; i < length; i++)
            {
                convert[i] = Convert.ToByte(hex.Substring(i * 2), 16);
            }

            return convert;
        }

        private void Connect()
        {
             if (serialPort != null)
             {
                 try
                 {
                     SerialPort_DataReceived();
                 }
                 catch (Exception ex)
                 {
                     MessageBox.Show($"데이터를 읽는 중 오류 발생: {ex.Message}");
                     Console.WriteLine(ex.ToString());
                 }
             }
        }

        private void Periodic_Trans_Unchecked(object sender, RoutedEventArgs e)
        {
            Periodic_Transmit = 0x00;
        }

        private void Periodic_Trans_Checked(object sender, RoutedEventArgs e)
        {
            Periodic_Transmit = 0x01;
        }

        private void Send_Packet_Status_Button_Click(object sender, RoutedEventArgs e)
        {
            byte checksum = 0;

            Packet_Status[0] = 0x1D;
            Packet_Status[1] = 0x41;
            Packet_Status[2] = 0x06;
            Packet_Status[3] = Periodic_Transmit;
            for (int i = 1; i < 4; i++)
            {
                checksum += Packet_Status[i];
            }
            byte Status_Checksum = (byte)((byte)(checksum & 0xff) | 0x80);
            Packet_Status[4] = Status_Checksum;
            Packet_Status[5] = 0x04;

            if (Periodic_Transmit == 0x00)
            {
                timer.Stop();

                try
                {
                    if (serialPort != null && serialPort.IsOpen)
                    {
                        serialPort.Write(Packet_Status, 0, Packet_Status.Length);
                    }
                    else
                    {
                        MessageBox.Show("Serial port is not open. Please connect first.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error sending data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }

                Tx_Ellipse.Fill = new SolidColorBrush(Colors.Red);

                Timer_Fill();
            }
            else
            {
                InitTimer();
            }
        }

        private void Open_Button_Checked(object sender, RoutedEventArgs e)
        {
            Valve1_value = 0x01;
        }

        private void Close_Button_Checked(object sender, RoutedEventArgs e)
        {
            Valve1_value = 0x00;
        }


        private void Valve_Send_Button_Click(object sender, RoutedEventArgs e)
        {
            timer.Stop();

            byte checksum = 0;

            Valve_Control[0] = 0x1D;
            Valve_Control[1] = 0x43;
            Valve_Control[2] = 0x06;
            Valve_Control[3] = (byte)(Valve1_value + Valve2_value);
            for (int i = 1; i < 4; i++)
            {
                checksum += Valve_Control[i];
            }
            byte Valve_Checksum = (byte)((byte)(checksum & 0xff) | 0x80);
            Valve_Control[4] = Valve_Checksum;
            Valve_Control[5] = 0x04;

            try
            {
                if (serialPort != null && serialPort.IsOpen)
                {
                    serialPort.Write(Valve_Control, 0, Valve_Control.Length);
                }
                else
                {
                    MessageBox.Show("Serial port is not open. Please connect first.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sending data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            if (Periodic_Transmit == 0x01)
            {
                Task.Delay(100).Wait();
                timer.Start();
            }
            else
            {
                timer.Stop();
            }

            Tx_Ellipse.Fill = new SolidColorBrush(Colors.Red);
        }

        private void Send_Fan_Pwm_Button_Click(object sender, RoutedEventArgs e)
        {
            byte checksum = 0;

            timer.Stop();

            Fan_Control[0] = 0x1D;
            Fan_Control[1] = 0x42;
            Fan_Control[2] = 0x0A;
            Fan_Control[3] = (byte)Int32.Parse(fan1_pwm.Text);
            Fan_Control[4] = (byte)Int32.Parse(fan2_pwm.Text);
            Fan_Control[5] = (byte)Int32.Parse(fan3_pwm.Text);
            Fan_Control[6] = (byte)Int32.Parse(fan4_pwm.Text);
            Fan_Control[7] = (byte)Int32.Parse(ecb_fan_pwm.Text);

            for (int i = 1; i < 8; i++)
            {
                checksum += Fan_Control[i];
            }
            byte Fan_Checksum = (byte)((byte)(checksum & 0xff) | 0x80);
            Fan_Control[8] = Fan_Checksum;
            Fan_Control[9] = 0x04;

            try
            {
                if (serialPort != null && serialPort.IsOpen)
                {
                    serialPort.Write(Fan_Control, 0, Fan_Control.Length);
                }
                else
                {
                    MessageBox.Show("Serial port is not open. Please connect first.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sending data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            Tx_Ellipse.Fill = new SolidColorBrush(Colors.Red);

            if(Periodic_Transmit == 0x01)
            {
                Task.Delay(100).Wait();
                timer.Start();
            }
            else
            {
                timer.Stop();
            }
        }

        private void Fan1_Pwm_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }

        private void Second_Fan1_Pwm_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Text_Log.Text = "";
        }

        private void con_temp1_Copy_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void LoadSerialPorts()
        {
            // 사용 가능한 시리얼 포트 목록을 가져와서 콤보박스에 추가합니다.
            string[] ports = SerialPort.GetPortNames();
            foreach (string port in ports)
            {
                serialp_port_box.Items.Add(port);
            }

            if (serialp_port_box.Items.Count > 0)
            {
                // 기본값으로 첫 번째 항목을 선택합니다.
                serialp_port_box.SelectedIndex = 0;
            }
        }

        private void Valve1_Close_checked(object sender, RoutedEventArgs e)
        {
            Valve2_value = 0x00;
        }

        private void Valve1_Open_checked(object sender, RoutedEventArgs e)
        {
            Valve2_value = 0x01;
        }

        private void Valve2_Close_checked(object sender, RoutedEventArgs e)
        {
            Valve2_value = 0x00;
        }

        private void Valve2_Open_checked(object sender, RoutedEventArgs e)
        {
            Valve2_value = 0x02;
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
