
using EF_CoreAssignment02.Data;
using Microsoft.EntityFrameworkCore;

namespace EF_CoreAssignment02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new EventHubDbContext();

        }
    }
}
