using System.Net;
using System.Net.Sockets;
using System.Windows;
using System.Windows.Media;

namespace Rig.Monitor
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            UpdateConnectionState(false);
        }

        private void ConnectButton_Click(
            object sender, RoutedEventArgs e)
        {
            string ip = IpTextBox.Text.Trim();
            string port = PortTextBox.Text.Trim();

            // 校验 IP 地址
            if (!IsValidIPv4(ip))
            {
                MessageBox.Show("请输入正确的 IPv4 地址");

                IpTextBox.Focus();
                IpTextBox.SelectAll();

                return;
            }

            // 校验端口
            if (!int.TryParse(port, out int portNumber)
                || portNumber is < 1 or > IPEndPoint.MaxPort)
            {
                MessageBox.Show("请输入 1 到 65535 之间的端口号");

                PortTextBox.Focus();
                PortTextBox.SelectAll();

                return;
            }

            // 当前仅模拟连接
            UpdateConnectionState(true);
        }

        private void DisconnectButton_Click(
            object sender, RoutedEventArgs e)
        {
            UpdateConnectionState(false);
        }

        private static bool IsValidIPv4(string ip)
        {
            return IPAddress.TryParse(ip, out var address)
                && address.AddressFamily == AddressFamily.InterNetwork
                && address.ToString() == ip;
        }

        private void UpdateConnectionState(bool isConnected)
        {
            StatusText.Text = isConnected
                ? $"模拟连接：{IpTextBox.Text.Trim()}:{PortTextBox.Text.Trim()}"
                : "当前状态：离线";

            StatusText.Foreground = isConnected
                ? Brushes.Green
                : Brushes.Red;

            ConnectButton.IsEnabled = !isConnected;
            DisconnectButton.IsEnabled = isConnected;

            IpTextBox.IsEnabled = !isConnected;
            PortTextBox.IsEnabled = !isConnected;
            AutoReconnectCheckBox.IsEnabled = !isConnected;
        }
    }
}