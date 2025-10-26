using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_02
{
  
  public enum ClientType
  {
    Разовый,
    Постоянный, // ...
    VIP
  }

  public class Client
  {
    string name;
    ClientType type;

    public string Name { get => name; }
    public ClientType Type { get => type; set => type = value; }

    public Client(string ClientName)
    {
      name = ClientName;

      //if (!String.IsNullOrEmpty(ClientName))
      //  name = ClientName;
      //else
      //  throw new Exception("Имя клиента не может быть пустым!");
    }

    ~Client()
    {
      Console.WriteLine($"Деструктор клиента \"{name}\" зачем-то отработал");
    }
  }
}
