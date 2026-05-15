// See https://aka.ms/new-console-template for more 
using System.Reflection.PortableExecutable;

namespace LibraryManagmentSystem;

class Program
{
    static void Main(string[] args)
    {
        AudioBook.play();

        LibraryManager libraryManager = new LibraryManager();
        int choice;
        do
        {
            libraryManager.Menu();
            //GC.Collect();
            Utils.readInt(0, 13, out choice);
            libraryManager.ExecuteAction(choice);
        } while (choice > 0);
    }
}