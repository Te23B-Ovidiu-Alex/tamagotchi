public class Tamagotchi
{
    private int hunger;
    private int boredom;
    private List<string> words = new List<string>();
    private bool isAlive = true;

    public string Name { get; set; }

    public void Feed()
    {
        hunger = Math.Max(0, hunger -2);
    }

    public void Hi()
    {
        if (words.Count > 0)
        {
            Random rnd = new Random();
            int index = rnd.Next(words.Count);
            Console.WriteLine($"{Name} säger: {words[index]}");
        }
        else
        {
            Console.WriteLine($"{Name} Kan inga ord ännu...");
        }
        ReduceBoredom();
    }

    public void Teach(string word)
    {
        words.Add(word);
        ReduceBoredom();
    }

    public void Tick()
    {
        hunger++;
        boredom++;
        if (hunger > 10 || boredom > 10)
        {
            isAlive = false;
        }
    }

    public void PrintStats()
    {
        Console.WriteLine($"Name: {Name}, Lever: {isAlive}, Hunger: {hunger}, Boredom: {boredom}");
    }

    public bool GetAlive()
    {
        return isAlive;
    }

    private void ReduceBoredom()
    {
        boredom = Math.Max(0, boredom -2);
    }
}
