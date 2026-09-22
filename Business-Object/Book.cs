using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Business_Object
{
    public class Book
    {
        private string id;
        private string title;
        private string author;
        private int price;

        //Auto implemented properties
        public string ?ID { get; set; }

        public string ?Title { get; set; }

        public string ?Author { get; set; }

        public int Price { get; set; }

        //Constructor
        public Book(string id,string title, string author, int price)
        {
            ID = id;
            Title = title;
            Author = author;
            Price = price;
        }

        //Object initializer constructor
        public Book()
        {

        }

        //Display Function

        public void DisplayInfo()
        {
            Console.WriteLine($"Book Id : {ID}\nBook Title: {Title}\nBook Author: {Author}\nBook price: {Price}");
        }
    }
}
