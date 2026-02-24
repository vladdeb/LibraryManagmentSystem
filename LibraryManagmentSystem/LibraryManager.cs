using System;
using System.Collections.Generic;
using System.Text;

public class LibraryManager
{
    private int _id = 0;
    private Library _lib;

    public LibraryManager()
    {
        _lib = new Library();
        _lib.AddItem(new Book(0, "Война и мир", 1869, "Лев Толстой", "АСТ", "Москва", "978-5-17-082650-5", 1225));
        _lib.AddItem(new Book(1, "1984", 1949, "Джордж Оруэлл", "Эксмо", "Москва", "978-5-04-088649-2", 328));
        _lib.AddItem(new Book(8, "Улисс", 1922, "Джеймс Джойс", "АСТ", "Москва", "978-5-17-092834-7", 736));
        _lib.AddItem(new Magazine(2, "National Geographic", 2023, "National Geographic Society", "Washington", 5));
        _lib.AddItem(new Magazine(6, "The Economist", 2024, "The Economist Group", "London", 1));
        _lib.AddItem(new ScientificJournal(3, "Nature", 2024, "Springer Nature", "Berlin", 7923, "Multidisciplinary", (float)69.5));
        _lib.AddItem(new ScientificJournal(7, "The Lancet", 2024, "Elsevier", "Amsterdam", 398, "Medicine", (float)79.3));
    }

    private void Menu()
    {
        Console.WriteLine("=====Библиотечная система=====");
        Console.WriteLine("1.Добавить книгу");
        Console.WriteLine("2.Добавить журнал");
        Console.WriteLine("3.Добавить электронную книгу");
        Console.WriteLine("4.Добавить аудиокнигу");
        Console.WriteLine("5.Добавить научный журнал");
        Console.WriteLine("6.Показать все материалы");
        Console.WriteLine("7.Показать доступные материалы");
        Console.WriteLine("8.Найти материал по ID");
        Console.WriteLine("9.Выдать материал");
        Console.WriteLine("10.Вернуть материал");
        Console.WriteLine("11.Удалить материал");
        Console.WriteLine("12. Очистить");
        Console.WriteLine("0.Выход");
    }
}
