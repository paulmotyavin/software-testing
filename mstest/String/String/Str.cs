using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String
{
    public class Str
    {
        public int Check(string line)
        {
            int i = 0;
            if (line.Length > 7) i++;
            if (line.Any(char.IsUpper)) i++;
            if (line.Any(char.IsLower)) i++;
            if (line.Any(char.IsDigit)) i++;
            string spec_symbols = "`~!@\"№#$;%^:&?*()-+=";
            foreach (var item in spec_symbols)
            {
                if (line.Contains(item))
                {
                    i++;
                    break;
                }
            }
            return i;
        }
    }
}