using System;

namespace C44_G01_AdvC_04
{
    public delegate string GetTitle(string b);
    public delegate string GetAuthors(string b);
    public delegate decimal GetPrice(string b);
    public class Program
    {
        static void Main(string[] args)
        {

            Book b1 = new Book("ISBN01", "HTml", ["Nilson"], Convert.ToDateTime("10/2/2003"), 250);

            GetTitle gt = BookFunctions.GetTitle;
            GetTitle gt1 = BookFunctions.GetAuthors;
            GetTitle gt2 = BookFunctions.GetPrice;

            //a)	Create User Defined Delegate with the same signature of methods existed in Bookfunctions class.
            Console.WriteLine("************* A-Use User Define Delegets *********************");
            b1.Show_Title(gt.Invoke(b1.ISBN));
            b1.Show_Author(gt1.Invoke(b1.ISBN));
            b1.Show_Price(gt2.Invoke(b1.ISBN));

            Console.WriteLine("******************** B-Built In Delegets *********************");
            Func<string,string> fundeleget=BookFunctions.GetTitle;
            b1.Show_Title(fundeleget.Invoke(b1.ISBN));

            Func<string, string> fundeleget2 =BookFunctions.GetAuthors;
            b1.Show_Author(fundeleget2.Invoke(b1.ISBN));

            Func<string, string> fundeleget3 =BookFunctions.GetPrice;
            b1.Show_Price(fundeleget3.Invoke(b1.ISBN));
           
            Console.WriteLine("****************** C-Anonymous Method(GetISBN).*************");

            Func<string, string> fun_Anonyms = delegate (string str) { return str; };
            Console.WriteLine(fun_Anonyms.Invoke(b1.ISBN));

            Func<string, string> fun_Anonyms1 = delegate (string str) { return str; };
            b1.Show_Title(fun_Anonyms1.Invoke(b1.ISBN));


            Func<string, string> fun_Anonyms2 = delegate (string str) { return str; };
            b1.Show_Author(fun_Anonyms1.Invoke(b1.ISBN));

            Func<string, string> fun_Anonyms3 = delegate (string str) { return str; };
            b1.Show_Price(fun_Anonyms1.Invoke(b1.ISBN));

            Console.WriteLine("****************** D-Lambda Expression(GetPublicationDate)..*************");
            Func<string, string> fun_Lamda1 = x=>x;
            b1.Show_Title(fun_Lamda1.Invoke(b1.ISBN));

            Func<DateTime, DateTime> fun_Lamda2 = x => x;
            Console.WriteLine(fun_Lamda2.Invoke(b1.PublicationDate));

            //****************************Part2******************

            Book[] books = { new Book("ISBN01", "HTml", ["Nilson"], Convert.ToDateTime("10/2/2003"), 250),
                             new Book("ISBN02", "Java", ["Jackob"], Convert.ToDateTime("10/2/2007"), 550),
                             new Book("ISBN03", "Payson", ["Macico"],Convert.ToDateTime("10/2/2010"), 600),
                             new Book("ISBN04", "C#", ["Naselo"], Convert.ToDateTime("10/2/2000"), 450),
                             new Book("ISBN05", "C++", ["Peterve"],Convert.ToDateTime("10/2/2006"), 300),
                             new Book("ISBN06", "Sql", ["Vdexer"], Convert.ToDateTime("10/2/2006"), 450),
                             new Book("ISBN07", "Orcale", ["Freber"], Convert.ToDateTime("10/2/2006"), 500)

                            };
            List<Book> List_Books= new List<Book>();
            List_Books.AddRange(books);
            Console.WriteLine("****************** Part2.*************");
            Library_Engine.ProcessBooks(List_Books, BookFunctions.GetTitle);
                
        }


    }

}
