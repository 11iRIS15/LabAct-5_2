using System;
using System.Collections.Generic;
using System.Linq;

class Item
{
    public string Code { get; private set; }
    public string Name { get; private set; }
    public double UnitPrice { get; private set; }
    public int CurrentStock { get; private set; }
    public int MinStock { get; private set; }
    public int[] SalesLast7Days { get; private set; }
    public int LeadTime { get; private set; } // in days

    public Item(string code, string name, double unitPrice, int currentStock, int minStock, int[] salesLast7Days, int leadTime)
    {
        Code = code;
        Name = name;
        UnitPrice = unitPrice;
        CurrentStock = currentStock;
        MinStock = minStock;
        SalesLast7Days = salesLast7Days;
        LeadTime = leadTime;
    }

    public bool NeedsReorder()
    {
        double averageDailySales = ComputeMovingAverage();
        double stockNeeded = averageDailySales * LeadTime;
        return stockNeeded > CurrentStock;
    }

    public double ComputeMovingAverage()
    {
        return SalesLast7Days.Average();
    }

    public double UrgencyScore()
    {
        double averageDailySales = ComputeMovingAverage();
        return (averageDailySales * LeadTime) - CurrentStock;
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<Item> items = new List<Item>();
        Console.Write("Enter the number of items: ");
        int itemCount = int.Parse(Console.ReadLine());

        for (int i = 0; i < itemCount; i++)
        {
            Console.Write($"Enter code for item {i + 1}: ");
            string code = Console.ReadLine();

            Console.Write($"Enter name for item {i + 1}: ");
            string name = Console.ReadLine();

            double unitPrice = GetPositiveDouble($"Enter unit price for item {i + 1}: ");
            int currentStock = GetPositiveInt($"Enter current stock for item {i + 1}: ");
            int minStock = GetPositiveInt($"Enter minimum stock for item {i + 1}: ");

            int[] salesLast7Days = new int[7];
            for (int j = 0; j < 7; j++)
            {
                salesLast7Days[j] = GetPositiveInt($"Enter sales for day {j + 1} for item {i + 1}: ");
            }

            int leadTime = GetPositiveInt($"Enter lead time (in days) for item {i + 1}: ");

            items.Add(new Item(code, name, unitPrice, currentStock, minStock, salesLast7Days, leadTime));
        }

        DisplayReorderList(items);
    }

    static double GetPositiveDouble(string prompt)
    {
        double value;
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), out value) && value >= 0)
            {
                return value;
            }
            Console.WriteLine("Invalid input. Please enter a positive number.");
        }
    }

    static int GetPositiveInt(string prompt)
    {
        int value;
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out value) && value >= 0)
            {
                return value;
            }
            Console.WriteLine("Invalid input. Please enter a non-negative integer.");
        }
    }

    static void DisplayReorderList(List<Item> items)
    {
        var reorderList = items.Where(item => item.NeedsReorder())
                                .OrderBy(item => item.UrgencyScore())
                                .ToList();

        Console.WriteLine("\nReorder List:");
        foreach (var item in reorderList)
        {
            Console.WriteLine($"Code: {item.Code}, Name: {item.Name}, Current Stock: {item.CurrentStock}, " +
                              $"Urgency Score: {item.UrgencyScore():F2}");
        }
    }
}
