using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ChatClient
{
    public partial class MainWindow : Window
    {
        UdpClient client =
            new UdpClient(
                new IPEndPoint(IPAddress.Any, 0));

        IPEndPoint server =
            new IPEndPoint(
                IPAddress.Parse("127.0.0.1"),
                5000);

        string nickname = "";
        string color = "White";
        string currentPrivate = "";

        public MainWindow()
        {
            InitializeComponent();

            Thread thread =
                new Thread(ReceiveMessages);

            thread.IsBackground = true;

            thread.Start();
        }

        void ReceiveMessages()
        {
            while (true)
            {
                try
                {
                    IPEndPoint end =
                        new IPEndPoint(IPAddress.Any, 0);

                    byte[] data =
                        client.Receive(ref end);

                    string text =
                        Encoding.UTF8.GetString(data);

                    Dispatcher.Invoke(() =>
                    {
                        string[] parts = text.Split('|');

                        if (parts[0] == "REGISTER_SUCCESS")
                        {
                            System.Windows.MessageBox.Show(
                                "Registered");
                        }

                        else if (parts[0] == "REGISTER_FAILED")
                        {
                            System.Windows.MessageBox.Show(
                                "Nickname already exists");
                        }

                        else if (parts[0] == "LOGIN_SUCCESS")
                        {
                            color = parts[1];

                            System.Windows.MessageBox.Show(
                                "Login success");
                        }

                        else if (parts[0] == "LOGIN_FAILED")
                        {
                            System.Windows.MessageBox.Show(
                                "User not found");
                        }

                        else if (parts[0] == "GLOBAL")
                        {
                            ListBoxItem item =
                                new ListBoxItem();

                            item.Content =
                                "[GLOBAL] " +
                                parts[1] +
                                ": " +
                                parts[3];

                            item.Foreground =
                                new SolidColorBrush(
                                    (Color)
                                    ColorConverter
                                    .ConvertFromString(parts[2]));

                            MessagesBox.Items.Add(item);
                        }

                        else if (parts[0] == "PRIVATE")
                        {
                            MessagesBox.Items.Add(
                                "[PRIVATE] " +
                                parts[1] +
                                ": " +
                                parts[2]);
                        }

                        else if (parts[0] == "PRIVATE_HISTORY")
                        {
                            MessagesBox.Items.Add(
                                "[HISTORY] " +
                                parts[1] +
                                ": " +
                                parts[2]);
                        }

                        else if (parts[0] == "NOTIFY")
                        {
                            System.Windows.MessageBox.Show(
                                parts[1]);
                        }
                    });
                }
                catch
                {

                }
            }
        }

        void Send(string text)
        {
            byte[] data =
                Encoding.UTF8.GetBytes(text);

            client.Send(
                data,
                data.Length,
                server);
        }

        private void Register_Click(
            object sender,
            RoutedEventArgs e)
        {
            nickname = NicknameBox.Text;

            if (ColorBox.SelectedItem != null)
            {
                color =
                    ((ComboBoxItem)
                    ColorBox.SelectedItem)
                    .Content
                    .ToString() ?? "White";
            }

            Send(
                "REGISTER|" +
                nickname +
                "|" +
                color);
        }

        private void Login_Click(
            object sender,
            RoutedEventArgs e)
        {
            nickname = NicknameBox.Text;

            Send(
                "LOGIN|" +
                nickname);
        }

        private void Send_Click(
            object sender,
            RoutedEventArgs e)
        {
            string message =
                MessageInput.Text;

            if (message == "")
                return;

            if (currentPrivate == "")
            {
                Send(
                    "GLOBAL|" +
                    nickname +
                    "|" +
                    message);
            }
            else
            {
                Send(
                    "PRIVATE|" +
                    nickname +
                    "|" +
                    currentPrivate +
                    "|" +
                    message);
            }

            MessageInput.Text = "";
        }

        private void OpenPrivate_Click(
            object sender,
            RoutedEventArgs e)
        {
            currentPrivate =
                PrivateUserBox.Text;

            MessagesBox.Items.Clear();

            Send(
                "GET_PRIVATE|" +
                nickname +
                "|" +
                currentPrivate);
        }

        protected override void OnClosed(
            EventArgs e)
        {
            Send(
                "EXIT|" +
                nickname);

            client.Close();

            base.OnClosed(e);
        }
    }
}