//using ClassTaskForCode;

//Console.WriteLine("How many books do you want to add?");
//int count = Convert.ToInt32(Console.ReadLine());

//Book[] books = new Book[count];
//for (int i = 0; i < count; i++)
//{
//    Console.WriteLine($"Enter details for book {i + 1}:");
//    Console.Write("Name: ");
//    string name = Console.ReadLine();
//    Console.Write("Price: ");
//    double price = Convert.ToDouble(Console.ReadLine());
//    Console.Write("Genre: ");
//    string genre = Console.ReadLine();
//    Console.Write("count: ");
//    int quantity = Convert.ToInt32(Console.ReadLine());
//    books[i] = new Book(name, price, genre);
//    Book book = new Book("The Great Gatsby", 10.99, "Fiction");
//    book.Count = quantity;
//    books[i] = book;
//}
//bool run = false;
//while (run)
//{
//    Console.WriteLine("n ===List ===");
//    Console.WriteLine("1.List For Price");
//    Console.WriteLine("2.Show All Books");
//    Console.WriteLine("0.Exit");
//    Console.WriteLine("Your Choice");
//    string choice = Console.ReadLine();
//    switch (choice)
//    {
//        case "1":
//            Console.WriteLine("Enter minimum price:");
//            double minPrice = Convert.ToDouble(Console.ReadLine());
//            Console.WriteLine("Enter maximum price:");
//            double maxPrice = Convert.ToDouble(Console.ReadLine());
//            foreach (var book in books)
//            {
//                if (book.Price >= minPrice && book.Price <= maxPrice)
//                {
//                    Console.WriteLine(book.DetailBook());
//                }
//            }
//            break;
//        case "2":
//            foreach (var book in books)
//            {
//                Console.WriteLine(book.DetailBook());
//            }
//            break;
//        case "0":
//            run = false;
//            break;
//        default:
//            Console.WriteLine("Invalid choice. Please try again.");
//            break;
//    }
//}

////
using ClassTaskForCode;

///
using System;

namespace ClassTaskForCode
{
    class Program
    {
        static void Main(string[] args)
        {
            // Hazır kitab bazası
            Book[] allBooks =
            {
                new Book("Harry Potter", 25.5, 10, "Fantasy"),
                new Book("Sherlock Holmes", 18.0, 5, "Detective"),
                new Book("The Hobbit", 22.0, 7, "Adventure"),
                new Book("Atomic Habits", 30.0, 12, "Self-Help"),
                new Book("1984", 15.5, 8, "Dystopia")
            };

            Console.Write("How much book do you want to see ");
            int count = int.Parse(Console.ReadLine());

            if (count > allBooks.Length)
                count = allBooks.Length;

            
            Book[] selectedBooks = new Book[count];
            Array.Copy(allBooks, selectedBooks, count);

            Console.WriteLine("\nAll book InSystem:");
            for (int i = 0; i < selectedBooks.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {selectedBooks[i].Name} - {selectedBooks[i].Price} AZN - {selectedBooks[i].Genre}");
            }

            while (true)
            {
                Console.WriteLine("\n==== MENU ====");
                Console.WriteLine("1. List book for price");
                Console.WriteLine("2. Show All Books");
                Console.WriteLine("3. Select a book with number");
                Console.WriteLine("0. Exit");
                Console.Write("Your Choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Min price: ");
                        double min = double.Parse(Console.ReadLine());
                        Console.Write("Max price : ");
                        double max = double.Parse(Console.ReadLine());

                        Console.WriteLine("\nList Result:");
                        foreach (var book in selectedBooks)
                        {
                            if (book.Price >= min && book.Price <= max)
                                Console.WriteLine(book.Detail());
                        }
                        break;

                    case "2":
                        Console.WriteLine("\nAll Books:");
                        foreach (var book in selectedBooks)
                        {
                            Console.WriteLine(book.Detail());
                        }
                        break;

                    case "3":
                        Console.WriteLine("\nBooks:");
                        for (int i = 0; i < selectedBooks.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {selectedBooks[i].Name}");
                        }

                        Console.Write(" ");
                        int index = int.Parse(Console.ReadLine()) - 1;

                        if (index >= 0 && index < selectedBooks.Length)
                            Console.WriteLine(selectedBooks[index].Detail());
                        else
                            Console.WriteLine("Wrong number");
                        break;

                    case "0":
                        Console.WriteLine("Exit");
                        return;

                    default:
                        Console.WriteLine("Wrong choice!");
                        break;
                }
            }
        }
    }

    class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public int Count { get; set; }

        public Product(string name, double price, int count)
        {
            Name = name;
            Price = price;
            Count = count;
        }

        public string Detail()
        {
            return $"Name: {Name}, Price: {Price} AZN, Count: {Count}";
        }
    }

    class Book : Product
    {
        public string Genre { get; set; }

        public Book(string name, double price, int count, string genre)
            : base(name, price, count)
        {
            Genre = genre;
        }

        public new string Detail()
        {
            return $"{base.Detail()}, Genre: {Genre}";
        }
    }
}