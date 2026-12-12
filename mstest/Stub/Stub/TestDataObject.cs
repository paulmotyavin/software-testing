using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stub
{
    public class TestDataObject
    {
        public List<Interval> GetFiles()
        {
            List<Interval> list = new List<Interval>();
            list.Add(new Interval("pitches.h", 1963));
            list.Add(new Interval("Без имени.txt", 2644));
            list.Add(new Interval("Реф бубена сверху.jpg", 3498));
            

            return list;
        }
    }
}
