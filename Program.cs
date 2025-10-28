using System.Text;
using System.Text.Json;

namespace JSON
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            try
            {
                string jsonText = File.ReadAllText("books.json", Encoding.UTF8);
                var books = JsonSerializer.Deserialize<List<Books>>(jsonText);

                foreach (var book in books)
                {
                    Console.WriteLine($"{book.title} - {book.author} - {book.price}kr");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}