using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_AdvC_04
{
   


    public  class Book
    {
        private string isbn;
        private string title;
        private decimal price;
        private DateTime publishdate;
        public string ISBN
        {
            get { return isbn; }
            set { isbn = value; }
        }
        public string Title {  get; set; }
        public string[] Authors {  get; set; }
        public DateTime PublicationDate { get; set; }   
        public decimal Price {  get; set; }

        public Book(string iSBN, string title, string[] authors, DateTime publicationDate, decimal price)
        {
            ISBN = iSBN;
            Title = title;
            Authors = authors;
            PublicationDate = publicationDate;
            Price = price;
        }

        public override string ToString()
        {
            return $"ISBN IS :{ISBN} Title IS {Title} Authors {Authors[0]} Publication Date IS {PublicationDate}  Price Is {Price}";
        }

        public  void Show_Title(string isb)
        {
            if (ISBN==isb)
            {  Console.WriteLine(Title); }
         }

        public void Show_Author(string isb)
        {
            if (ISBN == isb)
            {
                for (int i = 0; i < Authors.Length; i++)
                {
                    Console.WriteLine(Authors[i]);
                }
            }
        }
        public void Show_Price(string isb)
        {
            if (ISBN == isb)
            { Console.WriteLine(Price); }
        }

    }
}
