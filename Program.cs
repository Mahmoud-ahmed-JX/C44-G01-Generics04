namespace delegate_asmnt4
{
    internal class Program
    {
        static void Main(string[] args)
        {
           List<Book> books = new List<Book>()
           {
               new Book("123","OOP",["Rana","Hatem"],DateTime.Now,1200),
               new Book("122","Generic",["Mahmoud","Nour"],DateTime.Now,3200),
               new Book("333","Exam",["","Hatem"],DateTime.Now,400)


           };                                   
                                              //Anonymos function+Lambda expr
            LibraryEngine.processBooks(books, (book) => book.Price > 1000);
        }
    }
}
