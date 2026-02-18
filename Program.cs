using System;
using Round13;

class Program
{
    static void Main(string[] args)
    {
        var vasya = new Client("Вася", "uweullar@gmail.com", "89000000000", "Ленина 100");
        vasya.AddBalance(1000000000);
        Console.WriteLine(vasya);

        var milk = new Product()
        {
            Title = "Молоко 3,5%",
            Brand = "Вятушка",
            Price = 90
        };

        var bread = new Product()
        {
            Title = "Батон нарезной",
            Brand = "Хлебопечь",
            Price = 40
        };

        var milkItem = new OrderItem() { Amount = 3, Product = milk};
        milk.Price = 180;
        milkItem.Amount = 2;
        Console.WriteLine(milkItem.Sum);
        var breadItem = new OrderItem() {Amount = 2, Product = bread};
        Console.WriteLine(breadItem.Sum);

        var order = new Order()
        {
            Client = vasya,
            Number = "1235",
            Date = DateTime.Now,
            Items = new List<OrderItem>
            {
                milkItem, breadItem
            }


        };

        

        Console.WriteLine(order);
        //todo попробовать реализовать варианты оплаты, занести этот код в git :))))

    }


    static void RoundRou ()
    {


        Random rnd = new Random();
        Round[] rounds = new Round[10];

        Console.WriteLine("Создаём 10 случайных кругов:\n");

        // Создаём 10 кругов
        for (int i = 0; i < rounds.Length; i++)
        {
            double x = rnd.NextDouble() * 20 - 10;    
            double y = rnd.NextDouble() * 20 - 10;
            double r = rnd.NextDouble() * 4 + 1;    

            rounds[i] = new Round(x, y, r);
            Console.WriteLine($"[{i + 1}] {rounds[i]}");
        }

        Console.WriteLine("\nНажмите Enter, чтобы начать изменения...");
        Console.ReadLine();

        // Перемещаем случайные круги (примерно половину)
        Console.WriteLine("\nПеремещаем некоторые круги:\n");
        for (int i = 0; i < rounds.Length; i++)
        {
            if (rnd.NextDouble() < 0.55) // ~55% шанс
            {
                double newX = rnd.NextDouble() * 30 - 15; 
                double newY = rnd.NextDouble() * 30 - 15;
                rounds[i].MoveTo(newX, newY);
                Console.WriteLine($"Перемещён  [{i + 1}] → {rounds[i]}");
            }
        }

        // Увеличиваем радиус у некоторых кругов
        Console.WriteLine("\nУвеличиваем радиус у части кругов:\n");
        for (int i = 0; i < rounds.Length; i++)
        {
            if (rnd.NextDouble() < 0.4) 
            {
                double delta = rnd.NextDouble() * 3 + 0.5;
                double oldR = rounds[i].R;
                rounds[i].IncreaseRadius(delta);
                Console.WriteLine($"Увеличен   [{i + 1}] {oldR:F2} → {rounds[i].R:F2}   {rounds[i]}");
            }
        }

        Console.WriteLine("\nИтоговое состояние всех кругов:\n");
        for (int i = 0; i < rounds.Length; i++)
        {
            Console.WriteLine($"[{i + 1}] {rounds[i]}");
        }

        Console.WriteLine("\nГотово! Нажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}