using System;
using System.Linq;

namespace Lab_02
{
  public class Program
  {
    static void Main(string[] args)
    {

      CargoCompany company = CargoCompany.Source;
      company.AddTariff(new Tariff("Базовый", 1000));
      company.AddTariff(new Tariff("Продвинутый", 800));
      company.AddTariff(new Tariff("Максимальный", 600));

      company.AddClient("Коля");
      company.AddClient("Оля");
      company.AddClient("Святослав");

      // Заказы Коли
      company.AddOrder("Коля", 1, 145.0);
      company.AddOrder("Коля", 1, 200.0);
      company.AddOrder("Коля", 2, 350.45);

      int i1 = 1;
      while (i1 != 0)
      {
        i1 = ShowMenu("Основное меню: ", new string[] { "Клиенты", "Заказы", "Тарифы" });
        switch (i1)
        {
          case 1:
            int i2 = 1;
            while (i2 != 0)
            {
              i2 = ShowMenu("Меню работы с клиентами: ", new string[] { "Вывести список клиентов", "Найти клиента", "Создать клиента" });
              switch (i2)
              {
                case 1:
                  Console.WriteLine("Список клиентов:");
                  foreach (Client c in company.GetClients())
                    Console.WriteLine($"Имя клиента: {c.Name}, Тип клиента: {c.Type}");
                  break;
                case 2:
                  Console.Write("Введите имя клиента: ");
                  string s = Console.ReadLine().Trim();
                  if (!company.IsClientExist(s))
                  {
                    Console.WriteLine($"Клиент с именем \"{s}\" не найден");
                    break;
                  }
                  foreach (Client c in company.GetClients())
                    if (c.Name == s)
                    {
                      Console.WriteLine("Клиент найден");
                      Console.WriteLine($"Имя клиента: {c.Name}, Тип клиента: {c.Type}");
                      break;
                    }
                  break;
                case 3:
                  Console.Write("Введите имя создаваемого клиента: ");
                  string cName = Console.ReadLine().Trim();
                  try
                  {
                    if (String.IsNullOrEmpty(cName))
                    {
                      Console.WriteLine("Имя клиента не может быть пустым!");
                      break;
                    }
                    company.AddClient(cName);
                    Console.WriteLine($"Клиент с именем \"{cName}\" успешно создан.");
                  }
                  catch (Exception e)
                  {
                    Console.WriteLine("Ошибка! " + e.Message);
                  }
                  break;
              }
            }
            break;
          case 2:
            int i3 = 1;
            while (i3 != 0)
            {
              i3 = ShowMenu("Меню работы с заказами: ", new string[] { "Вывести список заказов", "Создать заказ" });
              switch (i3)
              {
                case 1:
                  Console.WriteLine("Список заказов:");
                  foreach (Order o in company.GetOrders())
                    Console.WriteLine($"Заказ {o.Num}, Дата: {o.Dt}, Клиент {o.Client.Name}, Тариф {o.T.Name} ({o.T.Price}руб.), Количество: {o.Count} Сумма: {o.Calculate()}");
                  Console.WriteLine($"Сумма всех заказов: {company.OrdersSumm()}");
                  break;
                case 2:
                  Console.WriteLine("Создание заказа");
                  Console.Write("Введите имя клиента: ");
                  string clientName = Console.ReadLine().Trim();
                  if (company.IsClientExist(clientName))
                  {
                    Console.WriteLine("Выберите тариф для заказа");
                    foreach (Tariff tar in company.GetTarifs())
                      Console.WriteLine($"{tar.Num} - {tar.Name}");
                    bool result = false;
                    int num;
                    do
                    {
                      string sTariff = Console.ReadLine();

                      result = int.TryParse(sTariff, out num);
                      if (!result)
                        Console.Write("Ожидается ввод целого числа ");
                      if (num < 1 || num > company.GetTarifs().Count())
                      {
                        Console.WriteLine($"Для выбора тарифа введите цифру от 1 до {company.GetTarifs().Count()}");
                        result = false;
                      }
                    } while (result == false);

                    Console.Write("Введите количество перевозимого груза: ");
                    result = false;
                    double count;
                    do
                    {
                      string sTariff = Console.ReadLine();
                      result = double.TryParse(sTariff, out count);
                      if (!result)
                        Console.Write("Ожидается ввод целого числа ");
                    } while (result == false);
                    try
                    {
                      company.AddOrder(clientName, num, count);
                    }
                    catch (Exception e)
                    {
                      Console.WriteLine(e.Message);
                    }
                  }
                  else
                    Console.WriteLine($"Клиент \"{clientName}\" не найден");

                  break;
              }
            }
            break;
          case 3:
            int i4 = 1;
            while (i4 != 0)
            {
              i4 = ShowMenu("Меню работы с тарифами: ", new string[] { "Вывести список тарифов", "Создать тариф" });
              switch (i4)
              {
                case 1:
                  Console.WriteLine("Список тарифов:");
                  foreach (Tariff tar in company.GetTarifs())
                    Console.WriteLine($"Тариф \"{tar.Name}\", Стоимость: {tar.Price}");
                  break;
                case 2:
                  Console.WriteLine("Создание тарифа");
                  Console.Write("Введите имя тарифа: ");
                  string tariffName = Console.ReadLine();

                  Console.Write("Введите стоимость перевозки по тарифу: ");
                  bool result = false;
                  double price;
                  do
                  {
                    string sPrice = Console.ReadLine();
                    result = double.TryParse(sPrice, out price);
                  } while (result == false);
                  Tariff t = new Tariff(tariffName, price);
                  company.AddTariff(t);

                  break;
              }
            }
            break;
        }
      }
    }

    static int ShowMenu(string MenuName, string[] MenuItems)
    {
      int result = 0;
      bool isValid = false;

      char[] chars = new char[MenuItems.Length + 1];
      for (int i = 0; i <= MenuItems.Length; i++)
        chars[i] = (char)(i + '0');

      while (!isValid)
      {
        Console.WriteLine();
        Console.WriteLine(MenuName);
        for (int i = 0; i < MenuItems.Length; i++)
        {
          Console.WriteLine(i + 1 + " - " + MenuItems[i]);
        }
        Console.WriteLine("0 - Выход");

        //ConsoleKeyInfo keyInfo = Console.ReadKey(false);
        char ch = Console.ReadKey().KeyChar;
        if (chars.Contains(ch))
        {
          isValid = true;
          result = ch - '0';
        }
      }
      Console.WriteLine();
      return result;
    }
  }
}
