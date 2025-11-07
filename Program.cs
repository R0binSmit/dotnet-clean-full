namespace Clean_Full;

internal class Program
{
    static async Task<int> Main(string[] args)
    {
        var command = new CleanFullCommand();
        return await command.ExecuteAsync(args);
    }
}
