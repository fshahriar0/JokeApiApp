using JokeConsole;

namespace JokeConsole
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using var httpClient = new HttpClient();

            // "Poor man's dependency injection": pass HttpClient into the service manually
            IJokeService jokeService = new JokeServiceJokeDevApi2(httpClient);

            List<Joke> jokes = await jokeService.GetJokesAsync();

            Console.WriteLine("Jokes:\n");

            int i = 1;
            foreach (Joke joke in jokes)
            {
                // ToString() will be called on the derived class
                Console.WriteLine($"{i}. {joke}");
                Console.WriteLine();
                i++;
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
