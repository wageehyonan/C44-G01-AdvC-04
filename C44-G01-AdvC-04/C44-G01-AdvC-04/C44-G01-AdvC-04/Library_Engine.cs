using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C44_G01_AdvC_04
{
   public class Library_Engine
    {
        public static void ProcessBooks (List<Book> Bbooks, GetTitle TitleDelg)
        {
            bool flage=Bbooks.Exists(x => x.ISBN== "ISBN05");
            Console.WriteLine(flage);

            Console.WriteLine( Bbooks.Find(x => x.ISBN == "ISBN01"));
            
            DateTime d = Convert.ToDateTime("10/2/2006");
            Console.WriteLine(Bbooks.FindAll(x => x.PublicationDate<d));
           
            Console.WriteLine(Bbooks.FindIndex(x => x.ISBN == "ISBN02"));

            Console.WriteLine(Bbooks.FindLast(x => x.PublicationDate == d));

            DateTime d2 = Convert.ToDateTime("10/2/2000");
            Console.WriteLine(Bbooks.FindLastIndex(x => x.PublicationDate > d2));

           Bbooks.ForEach(x => Console.WriteLine( x));

           bool b= Bbooks.TrueForAll(x => x.PublicationDate == d);
            Console.WriteLine(b);
        }
    }
}
