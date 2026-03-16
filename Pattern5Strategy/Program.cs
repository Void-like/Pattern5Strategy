using Pattern5Strategy.Models;
using Pattern5Strategy.Strategy;
using System.Text;

namespace Pattern5Strategy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            while (true) { 
                var order = new ShipmentOrder();
                var factory = new StrategyFactory();
                var calculator = new FreightCalculator();
                Console.Write("Введите вес (кг): ");
                order.Weight = double.Parse(Console.ReadLine());

                Console.Write("Введите объем (м3): ");
                order.Volume = double.Parse(Console.ReadLine());

                Console.Write("Введите расстояние (км): ");
                order.Distance = int.Parse(Console.ReadLine());

                Console.Write("Тип груза Standard/Hazardous: ");
                string typeInput = Console.ReadLine();
                if(typeInput == "Hazardous")
                {
                    order.Type = CargoType.Hazardous;
                }
                else
                {
                    order.Type = CargoType.Standard;
                }
                Console.Write("Он тебе срочно нужен?Да/Нет: ");
                string IsUrgentSelect = Console.ReadLine();
                if (IsUrgentSelect == "Да")
                {
                    order.IsUrgent = true;
                }
                else if(IsUrgentSelect == "Нет")
                {
                    order.IsUrgent = false;
                }

                Console.WriteLine("Доступные тарифы");
                Console.WriteLine("0. Сравнение тарифов ");
                Console.WriteLine("1. Стандарт (Наземный)");
                Console.WriteLine("2. Экспресс (Авиа)");
                Console.WriteLine("3. Опасный груз");
                Console.WriteLine("4. Холодная цепь");
                Console.WriteLine("5. Выходной день");
                Console.WriteLine("6. Выход");
                string choice = Console.ReadLine();

                factory.RegisterStrategy("WEEKEND", () => new WeekendDeliveryStrategy());

             

                if (choice == "0")
                {
                    Console.WriteLine("Сравнение тарифов");
                    var strategies = factory.GetAllStrategies();
              
                    strategies.Add(new WeekendDeliveryStrategy());

                    var results = calculator.CompareStrategies(order, strategies);

                    Console.WriteLine($"Стандарт (Наземный): {GetResult(results, "StandardGround")}");
                    Console.WriteLine($"Экспресс (Авиа): {GetResult(results, "AirFreight")}");
                    Console.WriteLine($"Опасный груз: {GetResult(results, "HazardousCargo")}");
                    Console.WriteLine($"Холодная цепь: {GetResult(results, "ColdChain")}");
                   
                }
                else if (choice == "6")
                {
                    break;
                }
                else
                {
                   
                    IFreightStrategy strategy = choice switch
                    {
                        "1" => new StandardGroundStrategy(),
                        "2" => new AirFreightStrategy(),
                        "3" => new HazardousCargoStrategy(),
                        "4" => new ColdChainStrategy(),
                        "5" => new WeekendDeliveryStrategy(),
                        _ => throw new ArgumentException("Неверный выбор")
                    };
                    
                    calculator.SetStrategy(strategy);                    
                    decimal cost = (decimal)calculator.GetTotalCost(order);
                    Console.WriteLine($"Стоимость доставки: {cost} в-баксов");
                    
                   
                }
            }
         
            static string GetResult(Dictionary<string, string> results, string key)
            {
                return results.ContainsKey(key) ? results[key] : "Недоступно для этого типа груза";
            }
        }
    }
}

