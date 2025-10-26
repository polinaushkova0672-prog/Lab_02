using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_02
{
  public class CargoCompany
  {

    List<Client> clients = new List<Client>();
    List<Tariff> tariffs = new List<Tariff>();
    List<Order> orders = new List<Order>();
    private static CargoCompany source = null;
    public static CargoCompany Source
    {
      get
      {
        if (source == null)
          source = new CargoCompany();

        return source;
      }
    }
    private CargoCompany() { }

    //public void AddClient(Client client)
    //{
    //    clients.Add(client);
    //}
    public void AddClient(string ClientName)
    {
      foreach (Client client in clients)
        if (client.Name == ClientName)
          throw new Exception("Клиент с таким именем уже существует");
      Client c = new Client(ClientName);
      clients.Add(c);
    }
    public bool IsClientExist(string ClientName)
    {
      foreach(Client c in clients)
        if(c.Name== ClientName) return true;
      return false;
    }
    public List<Client> GetClients()
    {
      return clients;
    }
    public void AddTariff(Tariff tariff)
    {
      tariffs.Add(tariff);
    }
    public Tariff GetTariffByName(string name)
    {
      return tariffs.FirstOrDefault(t => t.Name == name);
    }
    public Tariff GetTariffByNum(int num)
    {
      return tariffs.FirstOrDefault(t => t.Num == num);
    }
    public Client GetClientByName(string name)
    {
      return clients.FirstOrDefault(t => t.Name == name);
    }
    public void AddOrder(string ClientName, int tariffNum, double count)
    {
      Client client = GetClientByName(ClientName);
      if (client == null)
      {
        Console.WriteLine($"Клиент с именем \"{ClientName}\" не найден, заказ не создан.");
        return;
      }
      Tariff t = GetTariffByNum(tariffNum);
      if (t == null)
      {
        Console.WriteLine($"Тариф с номером \"{tariffNum}\" не найден, заказ не создан.");
        return;
      }

      Order o = new Order(client, t, count);
      orders.Add(o);

      int ordersClientCount = 0;
      foreach (Order order in orders)
      {
        if (order.Client == client) ordersClientCount++;
      }
      if (ordersClientCount > 1 && ordersClientCount < 5 && client.Type == ClientType.Разовый)
      {
        client.Type = ClientType.Постоянный;
        Console.WriteLine($"Тип клиента \"{client.Name}\" изменен на {client.Type}");
      }
      else if (ordersClientCount >= 5)
      {
        client.Type = ClientType.VIP;
        Console.WriteLine($"Тип клиента \"{client.Name}\" изменен на {client.Type}");
      }
    }
    public List<Order> GetOrders()
    {
      return orders;
    }

    public IEnumerable<Tariff> GetTarifs()
    {
      return tariffs;
    }

    public double OrdersSumm()
    {
      double sum = 0;
      foreach (Order order in orders)
        sum += order.Calculate();
      return sum;
    }
  }
}
