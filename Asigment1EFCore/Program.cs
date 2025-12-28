using Asigment1EFCore.DatabaseContext;

namespace Asigment1EFCore
{
    internal class Program
    {
        static void Main()
        {
            using AppDbContext db = new AppDbContext();
        }
    }
}
