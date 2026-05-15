using LibraryManagmentSystem.Factories;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;


namespace LibraryManagmentSystem
{
    internal static class Utils
    {

        const int ISBN_LEN = 17;
        public static void readInt(int min, int max, out int x)
        {
            while (true)
            {
                try
                {
                    x = Convert.ToInt32(Console.ReadLine());
                    if (min <= x && x <= max)
                    {
                        break;
                    }
                    else
                    {
                        Console.Error.WriteLine("Число должно быть от {0} до {1}", min, max);
                    }
                }
                catch (FormatException)
                {
                    Console.Error.WriteLine("Должно быть число");
                }
                catch (OverflowException)
                {
                    Console.Error.WriteLine("Число должно быть от {0} до {1}", min, max);
                }
            }
        }

        public static void readFloat(int min, int max, out float x)
        {
            while (true)
            {
                try
                {
                    x = (float)Convert.ToDouble(Console.ReadLine());
                    if (min <= x && x <= max)
                    {
                        break;
                    }
                    else
                    {
                        Console.Error.WriteLine("Число должно быть от {0} до {1}", min, max);
                    }
                }
                catch (FormatException)
                {
                    Console.Error.WriteLine("Должно быть число");
                }
                catch (OverflowException)
                {
                    Console.Error.WriteLine("Число должно быть от {0} до {1}", min, max);
                }
            }
        }
        public static bool CheckISBN(string isbn)
        {
            if (isbn.Count('-') != 4) return false;
            string cleanIsbn = isbn.Replace("-", "");

            if (cleanIsbn.Length != 13) return false;

            int sum = 0;
            for (int i = 0; i < 12; i++)
            {
                if (cleanIsbn[i] < '0' || cleanIsbn[i] > '9') return false; 
                sum += (cleanIsbn[i] - '0') * (1 + 2 * (i % 2));
            }

            int remainder = sum % 10;
            int checkDigit = (10 - remainder) % 10;

            int lastDigit = int.Parse(cleanIsbn[12].ToString());

            return checkDigit == lastDigit;
        }
        public static void AskItem(out string title, out int year, out string publisherName, out string publisherCity)
        {
            Console.Write("Введите название: ");
            title = Console.ReadLine();
            Console.Write("Введите год создания: ");
            Utils.readInt(-10000, 2026, out year);
            Console.Write("Введите издательство: ");
            publisherName = Console.ReadLine();
            Console.Write("Введите город издателя: ");
            publisherCity = Console.ReadLine();
        }

        public static void AskBook(out string title, out int year, out string publisherName, out string publisherCity, out string author, out string isbn, out int pages)
        {
            AskItem(out title, out year, out publisherName, out publisherCity);
            Console.Write("Введите автора: ");
            author = Console.ReadLine();
            Console.Write("Введите ISBN: ");
            bool f = false;
            do
            {
                isbn = Console.ReadLine();
                f |= CheckISBN(isbn) & !Book.IsISBNUsed(isbn);
            } while (!f);
            Console.Write("Введите число страниц: ");
            Utils.readInt(1, 1000000, out pages);
        }

        public static void AskEBook(out string title, out int year, out string publisherName, out string publisherCity, out string author, out string isbn, out int pages, out string format, out int size)
        {
            AskBook(out title, out year, out publisherName, out publisherCity, out author, out isbn, out pages);
            Console.Write("Введите формат файла: ");
            format = Console.ReadLine();
            Console.Write("Введите размер файла: ");
            Utils.readInt(1, 100000000, out size);
        }

        public static void AskAudioBook(out string title, out int year, out string publisherName, out string publisherCity, out string author, out string isbn, out int pages, out string narrator, out int duration)
        {
            AskBook(out title, out year, out publisherName, out publisherCity, out author, out isbn, out pages);
            Console.Write("Введите наратора: ");
            narrator = Console.ReadLine();
            Console.Write("Введите длительность(в секундах): ");
            Utils.readInt(1, 100000000, out duration);
        }

        public static void AskMagazine(out string title, out int year, out string publisherName, out string publisherCity, out int issueNumber)
        {
            AskItem(out title, out year, out publisherName, out publisherCity);
            Console.Write("Введите номер журнала: ");
            Utils.readInt(1, 1000000, out issueNumber);
        }

        public static void AskScientificJournal(out string title, out int year, out string publisherName, out string publisherCity, out int issueNumber, out string field, out float impactFactor)
        {
            AskMagazine(out title, out year, out publisherName, out publisherCity, out issueNumber);
            Console.Write("Введите область науки: ");
            field = Console.ReadLine();
            Console.Write("Введите импакт-фактор: ");
            Utils.readFloat(1, 1000000, out impactFactor);
        }
    }
}
