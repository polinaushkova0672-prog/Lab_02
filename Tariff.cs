using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_02
{
  public class Tariff
  {
    static int TariffID = 0;
    string name;
    int num;
    double price;

    public string Name { get => name; }
    public double Price { get => price; }
    public int Num { get => num; }

    public Tariff(string TariffName, double TariffPrice)
    {
      if (String.IsNullOrEmpty(TariffName))
        throw new Exception("Наименование тарифа не может быть пустым!");
      name = TariffName;

      if (TariffPrice <= 0.0)
        throw new Exception("Стоимость тарифа должна быть положительной!");
      price = TariffPrice;
      num = ++TariffID;
    }
  }
}
