using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stub
{
    public class FileManager
    {
        public List<Interval> FindAmountFiles(float from_size, float to_size)
        {
            FileDataObject obj = new FileDataObject(); // класс поиска по файловой системе
            //TestDataObject obj = new TestDataObject(); // заглушка для тестирования

            List<Interval> files = obj.GetFiles();
            List<Interval> send = new List<Interval>();
            foreach (Interval file in files)
            {
                if (file.Size >= from_size && file.Size <= to_size)
                    send.Add(file);
            }

            return send;
        }
        
    }

}
