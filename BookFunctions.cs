using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace delegate_asmnt4
{
    public delegate string TostringDelegate();
    internal class BookFunctions
    {
        public static string GetTitle(Book B)
        {
            return B.Title;
        }

        public static string[] GetAuthors(Book B) { 
            return B.Authors;
        }

        public static string GetPrice(Book B) {
            //Anonymos Function + User delegate + lambda expr
          TostringDelegate tostringDelegate=()=>B.Price.ToString();
            return tostringDelegate();
                    }

        //Lambda expr
        public static string GetpublicationDate(Book B) =>B.PublicationDate.Date.ToString();
    }
}
