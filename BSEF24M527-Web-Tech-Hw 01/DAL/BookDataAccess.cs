using Business_Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class BookDataAccess
    {
        public void AddBook(Book book)
        {
            StreamWriter sw = new StreamWriter("books.txt", append: true);
            String line = $"{book.ID}, {book.Title}, {book.Author}, {book.Price}";
            sw.WriteLine(line);
            sw.Close();
            Console.WriteLine("Book added successfully...");
        }


        public List<Book> ViewAllBooks()
        {
            List<Book> list = new List<Book>();
            StreamReader sr = new StreamReader("books.txt");
            string line = sr.ReadLine();
            while (line != null)
            {
                Book b = new Book();

                string[] data = line.Split(",");

                b.ID = data[0];
                b.Title = data[1];
                b.Author = data[2];
                b.Price = int.Parse(data[3]);

                list.Add(b);
                line = sr.ReadLine();
            }
            sr.Close();
            return list;
        }

        public Book FindBookById(string id)
        {
            StreamReader sr = new StreamReader("books.txt");
            string line = sr.ReadLine();
            while (line != null)
            {
                Book b = new Book();

                string[] data = line.Split(",");

                b.ID = data[0];
                b.Title = data[1];
                b.Author = data[2];
                b.Price = int.Parse(data[3]);

                if (b.ID == id)
                {
                    sr.Close();
                    return b;

                }
                line = sr.ReadLine();
            }
            sr.Close();
            return null;
        }

        public bool CreateBackup()
        {
            StreamWriter sw = new StreamWriter("books_backup.txt", append: true);
            StreamReader sr = new StreamReader("books.txt");
            string line = sr.ReadLine();
            while (line != null)
            {
                sw.WriteLine(line);
                line=sr.ReadLine();
            }
            sw.Close();
            sr.Close();

            return true;
        }

        public void MenuDriven(int option)
        {
            if (option == 1)
            {
                Console.WriteLine("\n-------Option 1------\n");
                Console.Write("Enter id of book: ");
                string id = Console.ReadLine();

                Console.Write("Enter title of book: ");
                string title = Console.ReadLine();

                Console.Write("Enter author of the book: ");
                string author = Console.ReadLine();

                Console.Write("Enter price of the book: ");
                int price = int.Parse(Console.ReadLine());

                Book b = new Book(id, title, author, price);

                AddBook(b);
            }
            else if(option == 2)
            {
                Console.WriteLine("\n-------Option 2------\n");
                List<Book> BookList = ViewAllBooks();
                foreach (Book booklist in BookList)
                {
                    Console.WriteLine(booklist.ID);
                    Console.WriteLine(booklist.Title);
                    Console.WriteLine(booklist.Author);
                    Console.WriteLine(booklist.Price);
                    Console.WriteLine("----------------------------");
                }

            }
            else if (option == 3)
            {
                Console.WriteLine("\n-------Option 3------\n");
                Console.Write("Enter id to find book: ");
                string search_id = Console.ReadLine();

                Book get_book_by_id = FindBookById(search_id);
                if (get_book_by_id != null)
                {
                    Console.WriteLine(get_book_by_id.ID);
                    Console.WriteLine(get_book_by_id.Title);
                    Console.WriteLine(get_book_by_id.Author);
                    Console.WriteLine(get_book_by_id.Price);
                }
                else
                {
                    Console.WriteLine("Book not found!!!!\n\n");
                }
            }
            else if(option == 4)
            {
                Console.WriteLine("\n-------Option 4------\n");
                bool i = CreateBackup();
                if (i == true)
                {
                    Console.WriteLine("Backup created successfully.....\n\n");
                }
            }
            else if(option == 5)
            {
                Console.WriteLine("\n-------Option 5------");
                return;
            }
            else
            {
                Console.WriteLine("Please enter a correct option from (1-5)...");
            }
        }
    }
}
