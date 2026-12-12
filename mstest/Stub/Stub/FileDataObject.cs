using System.Collections.Generic;
using System.IO;

namespace Stub
{
    public class FileDataObject
    {
        public List<Interval> GetFiles()
        {
            string path = System.Environment.GetEnvironmentVariable("QA_STUB_DIRECTORY") ?? Directory.GetCurrentDirectory(); // путь поиска файла

            List<Interval> list = new List<Interval>();
            DirectoryInfo d = new DirectoryInfo(path);
            FileInfo[] files = d.GetFiles();

            foreach (var file in files) //формирование листа из названий файлов с расширением
            {
                Interval thing = new Interval(file.Name, file.Length);
                list.Add(thing);
            }

            return list;
        }
    }
}
