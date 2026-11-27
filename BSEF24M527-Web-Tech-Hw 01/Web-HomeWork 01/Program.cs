using Business_Object;
using DAL;

namespace Web_HomeWork_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BookDataAccess bookDal = new BookDataAccess();
            Console.WriteLine("-------You can continuously add books you want at once-----");
            while (true)
            {
               
                Console.Write("Enter id of book: ");
                string id = Console.ReadLine();
                

                Console.Write("Enter title of book: ");
                string title = Console.ReadLine();

                Console.Write("Enter author of the book: ");
                string author = Console.ReadLine();

                Console.Write("Enter price of the book: ");
                int price = int.Parse(Console.ReadLine());

                Book b = new Book(id, title, author, price);
                Console.WriteLine("\n-------Display Book Information-------");
                b.DisplayInfo();


                Console.WriteLine("\n\n-------Add Book-------");
                
                bookDal.AddBook(b);

                Console.Write("\nPress exit in lowercase if you entered all your books....if you want keep entering press enter key:");
                string exit = Console.ReadLine();

                if(exit == "exit")
                {
                    break;
                }

            }
            
            Console.WriteLine("\n\n-------View All Books-------");
            List<Book> BookList = bookDal.ViewAllBooks();
            foreach (Book book in BookList)
            {
                Console.WriteLine(book.ID);
                Console.WriteLine(book.Title);
                Console.WriteLine(book.Author);
                Console.WriteLine(book.Price);
                Console.WriteLine("------------------------");
            }

            Console.WriteLine("\n\n-------Get Book By Id-------");
            Console.Write("Enter id to find book: ");
            string search_id = Console.ReadLine();
            Book get_book_by_id = bookDal.FindBookById(search_id);
            if (get_book_by_id != null)
            {
                Console.WriteLine(get_book_by_id.ID);
                Console.WriteLine(get_book_by_id.Title);
                Console.WriteLine(get_book_by_id.Author);
                Console.WriteLine(get_book_by_id.Price);
            }
            else
            {
                Console.WriteLine("Book not found!!!!\n");
            }


            Console.WriteLine("\n\n-------Create Backup-------");
            bool i=bookDal.CreateBackup();
            if (i == true)
            {
                Console.WriteLine("Backup created successfully.....\n\n");
            }

            Console.WriteLine("\n\n-------Menu Driven-------");
            while (true)
            {
                Console.Write("Option 1: performs the Add Book functionality.\nOption 2: performs the View All Books functionality.\nOption 3: performs the Find Book by ID functionality.\nOption 4: performs the Create Backup functionality.\nOption 5: terminates the application.\nEnter option: ");
                int opt = int.Parse(Console.ReadLine());
                if(opt == 5)
                {
                    break;
                }

                bookDal.MenuDriven(opt);
            }
        }
    }
}
