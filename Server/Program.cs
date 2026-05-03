using DataModel;
using LinqToDB;
using NetworkLib;
using Osterhase.Models;
using System.Net;
using System.Net.Sockets;

namespace Server
{
    class Program
    {
        private TcpListener _listener;
        private BaseDB _db;
        private List<Person> _personen;

        public static void Main()
        {
            Program p = new Program();

            Console.ReadLine();
        }

        public Program()
        {
            DataOptions<BaseDB> options = new DataOptions<BaseDB>(new DataOptions().UseSQLite("Data Source=datenbank.db"));
            _db = new BaseDB(options);

            _personen = _db.People.ToList();

            _listener = new TcpListener(IPAddress.Any, 55555);
            _listener.Start();

            ThreadPool.QueueUserWorkItem(o => ServerFunctions());
        }

        private void ServerFunctions()
        {
            while (true)
            {
                TcpClient client = _listener.AcceptTcpClient();
                Transfer<MSG> transfer = new Transfer<MSG>(client);
                transfer.OnMessageReceived += (s, msg) => Receive(msg, transfer);
                transfer.OnDisconnected += (s, e) => Disconnect(transfer);
            }
        }

        private void Receive(MSG msg, Transfer<MSG> t)
        {
            if (msg.MessageType == MSG.Type.SEARCH)
            {
                MSG result = new MSG { MessageType = MSG.Type.RESULT };

                foreach(Person p in _personen)
                {
                    result.PersonModels.Add(new PersonModel { Name = p.Name, Longitude = (double)p.Longitude, Latitude = (double)p.Latitude });
                }

                t.Send(result);

                Console.WriteLine("Sent");
            }
            else if (msg.MessageType == MSG.Type.INSERT)
            {
                _db.Insert(new Person { Name = msg.PersonModel.Name, Longitude = (decimal)msg.PersonModel.Longitude, Latitude = (decimal)msg.PersonModel.Latitude });
                _personen = _db.People.ToList();

                MSG result = new MSG { MessageType = MSG.Type.RESULT };

                foreach (Person p in _personen)
                {
                    result.PersonModels.Add(new PersonModel { Name = p.Name, Longitude = (double)p.Longitude, Latitude = (double)p.Latitude });
                }

                t.Send(result);

                Console.WriteLine("Sent");
            }
        }

        private void Disconnect(Transfer<MSG> t)
        {
            Console.WriteLine("Client disconnected!");
        }
    }
}
