using DBFirstConsoleAssignment.Models;

internal class Program
{
    private static void Main(string[] args)
    {
        FlowerContext flowerContext = new FlowerContext();
        // Add a new flower
        Flower newFlower = new Flower
        {
            Name = "Rose",
            Color = "Red",
            Price = 10.99m,
            Availability = true
        };
        flowerContext.Flowers.Add(newFlower);
        flowerContext.SaveChanges();
        Console.WriteLine("New flower added successfully!");
        foreach (var flower in flowerContext.Flowers)
        {
            Console.WriteLine($"FlowerID: {flower.FlowerId}, Name: {flower.Name}, Color: {flower.Color}, Price: {flower.Price}, Availability: {flower.Availability}");
        }

    }
}