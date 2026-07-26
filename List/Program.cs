namespace Lists
{
    public class  Program
    {
        static void Main(string[] args)
        {
            List<string> fruits = new List<string> { "Apple", "Banana", "Cherry" };
            //Add items
            fruits.Add("Kiwi");
            //Add items as a range
            fruits.AddRange(new string[] { "Naartjie", "Fig" });
            //Remove Item
            fruits.Remove("Banana");
            Console.WriteLine($"The first fruit is: {fruits[0]}\n");
            Console.WriteLine("Current list of fruits");
            foreach(string fruit in fruits)
            {
                Console.WriteLine($"{fruit}");
            }
            bool hasApple = fruits.Contains("Apple");
            Console.WriteLine($"\n Contains Apple: {hasApple}");
            Console.WriteLine($"Total fruits in the list: {fruits.Count}");
        }
    }
}
