using _05_19;

public class Program
{
    static List<fish> fishlist;
    static async Task Main(string[] args)
    {
        
        serverConnection server = new serverConnection("http://127.0.0.1:3000");

        fishlist = await server.GetFish();
        fishlist.ForEach(fish => Console.WriteLine(fish));
        Console.WriteLine(fishlist.Count);
        Console.WriteLine(fishlist.Sum(x => x.weight));
       




    }
}
