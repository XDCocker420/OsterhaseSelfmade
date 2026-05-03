using NetworkLib;
using Osterhase.Models;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Osterhase
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private TcpClient _client;
        private Transfer<NetworkLib.MSG> _transfer;
        private List<PersonModel> _personModels;
        private Controller _controller;

        public MainWindow()
        {
            InitializeComponent();

            _controller = new Controller();

            DataContext = _controller;

            _client = new TcpClient("127.0.0.1", 55555);
            _transfer = new Transfer<NetworkLib.MSG>(_client);

            _transfer.OnMessageReceived += (s, msg) => Receive(msg, _transfer);
            _transfer.OnDisconnected += (s, e) => Disconnect(_transfer);

            _transfer.Send(new NetworkLib.MSG { MessageType = NetworkLib.MSG.Type.SEARCH });

            Map.SizeChanged += (s, e) => Resize();
        }

        private void Receive(NetworkLib.MSG msg, Transfer<NetworkLib.MSG> t)
        {
            if (msg.MessageType == NetworkLib.MSG.Type.RESULT)
            {
                _personModels = msg.PersonModels;

                Dispatcher.Invoke(() =>
                {
                    _controller.PersonCollection.Clear();

                    foreach (PersonModel p in _personModels)
                    {
                        _controller.PersonCollection.Add(p);
                    }

                    Map.Children.Clear();

                    foreach(PersonModel p in _controller.PersonCollection)
                    {
                        DrawDot(p);
                    }
                });
            }
        }

        private void Disconnect(Transfer<NetworkLib.MSG> t)
        {

        }

        private void CommandBinding_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        private void CommandBinding_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            NewPersonDialog dialog = new NewPersonDialog();
            if (dialog.ShowDialog() == true)
            {
                _transfer.Send(new NetworkLib.MSG { MessageType = NetworkLib.MSG.Type.INSERT, PersonModel = new PersonModel { Name = dialog.Name, Longitude = dialog.Longitude, Latitude = dialog.Latitude } });
            }
        }

        private void DrawDot(PersonModel p)
        {
            double x = (p.Longitude - 16.209652) / (16.281017 - 16.209652) * Map.ActualWidth;
            double y = (47.846533 - p.Latitude) / (47.846533 - 47.786898) * Map.ActualHeight;

            Ellipse e = new Ellipse();
            e.Fill = Brushes.Red;
            e.Width = 8;
            e.Height = 8;
            e.Tag = p;

            e.MouseLeftButtonDown += DotClicked;

            Canvas.SetLeft(e, x - 4);
            Canvas.SetTop(e, y - 4);

            Map.Children.Add(e);
        }

        public void DotClicked(object sender, MouseEventArgs e)
        {
            Ellipse el = sender as Ellipse;

            PersonModel p = (PersonModel)el.Tag;
        }

        public void Resize()
        {
            Map.Children.Clear();

            foreach(PersonModel p in _controller.PersonCollection)
            {
                DrawDot(p);
            }
        }
    }
}
