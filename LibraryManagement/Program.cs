using System;
using LibraryManagement.Models;
using LibraryManagement.Services;

namespace LibraryManagement
{
    public class Program
    {
        static void Main()
        {
            Library library = new Library();
            int choice;



            do
            {
                Console.WriteLine("1. Kitab elave et");
                Console.WriteLine("2. İstifadeçi qeydiyyat");
                Console.WriteLine("3. Kitab icareye götür");
                Console.WriteLine("4. Kitab qaytar");
                Console.WriteLine("5. Bütün kitablari göster");
                Console.WriteLine("6. Axtariş");
                Console.WriteLine("0.Çixiş");

                choice = int.Parse(Console.ReadLine());
            }
            while (choice != 0);
        }
    }
}
