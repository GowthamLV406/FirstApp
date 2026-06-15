using System.Text.Json;

namespace MyFirstApp.Utilities
{
    static class PrintHelper
    {
        public static void PrintList<T>(List<T> items)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            Console.WriteLine(JsonSerializer.Serialize(items, options));
        }
    }
}
