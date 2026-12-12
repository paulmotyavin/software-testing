using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stub
{
    internal class Program
    {
        static void Main()
        {
            string fileName = "kod_pianino.txt";//название файла, который ищем
            Console.WriteLine("Приложение по поиску количества файлов в папке интервала веса");
            Console.WriteLine("Введите размер файлов и их единицу измерения:\n1. Байты(Б)\n2. КилоБайты(КБ)\n3. МегаБайты(МБ)\n4. ГигаБайты(ГБ)");
            Console.WriteLine("Введите начальный размер поиска (Пример: \"5 КБ\": ");
            string from_size = Console.ReadLine();

            Console.WriteLine("Введите конечный размер поиска (Пример: \"19,5 МБ\": ");
            string to_size = Console.ReadLine();
            string[] from = from_size.Split(' ');
            string[] to = to_size.Split(' ');

            if (float.TryParse(from[0], out float size1))
            {
                try
                {
                    if (from[1] == "Б") size1 *= 1;
                    else if (from[1] == "КБ") size1 = size1 * 1024;
                    else if (from[1] == "МБ") size1 = size1 * 1024 * 1024;
                    else if (from[1] == "ГБ") size1 = size1 * 1024 * 1024 * 1024;
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("Не удалось распознать единицу измерения. Попробуйте снова!");
                        Main();
                    }
                }catch (Exception e)
                {
                    Console.Clear();
                    Console.WriteLine("Кажется вы что-то упустили... Попробуйте снова!");
                    Main();
                }
                

            }
            else
            {
                Console.Clear();
                Console.WriteLine("Некорректный ввод размера. Попробуйте снова");
                Main();
            }

            if (float.TryParse(to[0], out float size2))
            {
                try
                {
                    if (to[1] == "Б") size2 *= 1;
                    else if (to[1] == "КБ") size2 = size2 * 1024;
                    else if (to[1] == "МБ") size2 = size2 * 1024 * 1024;
                    else if (to[1] == "ГБ") size2 = size2 * 1024 * 1024 * 1024;
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("Не удалось распознать единицу измерения. Попробуйте снова!");
                        Main();
                    }
                } catch (Exception e)
                {
                    Console.Clear();
                    Console.WriteLine("Кажется вы что-то упустили... Попробуйте снова!");
                    Main(); 
                }


            }
            else
            {
                Console.Clear();
                Console.WriteLine("Некорректный ввод размера. Попробуйте снова");
                Main();
            }

            if (size1 > size2)
            {
                Console.Clear();
                Console.WriteLine("Некорректный интервал поиска (min<max). Попробуйте снова");
                Main();
            }

            FileManager mgr = new FileManager(); // экземпляр класса

            List<Interval> result_list = mgr.FindAmountFiles(size1, size2);// возвращение листа с файлами, входящими в интервал от и до
            Console.WriteLine("\n\nКоличество найденных файлов в промежутке от " + from_size + " до " + to_size + ": ");
            Console.WriteLine("** " + result_list.Count + " **");
            if (result_list.Count > 0)
            {
                Console.WriteLine("\n\n**Список файлов и их размер в байтах**");
                foreach (Interval i in result_list)
                    Console.WriteLine(i.Name + "\t\t" + i.Size + " Б");
            }

            Console.ReadKey();
        }
    }
}
