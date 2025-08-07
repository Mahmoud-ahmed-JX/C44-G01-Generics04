using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace delegate_asmnt4
{
    internal class LibraryEngine
    {
        //BCL Delegates
        public static void processBooks(List<Book> blist, Predicate<Book> fptr)
        {
            foreach (Book book in blist)
            {
                Console.WriteLine(fptr(book)?book:false);
            }

        }
    }
}
