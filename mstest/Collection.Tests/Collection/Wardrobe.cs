using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collection
{
    public class Wardrobe
    {
        public List<double> Discriminant(int a, int b, int c)
        {
            List<double> result = new List<double>();
            double dis = Math.Pow(b,2) - 4 * a * c;
            double dis_sqrt = Math.Sqrt(dis);
            if (dis > 0)
            {
                double x1 = ((-b + dis_sqrt) / (2 * a));
                double x2 = ((-b - dis_sqrt) / (2 * a));
                result.Add(x1);
                result.Add(x2);
            }
            else if (dis == 0)
            {
                double x = ((-b + dis_sqrt) / (2 * a));
                result.Add(x);
            }
            else result = null;
            return result;
        }

        public List<float> ProcentOfNumber(float number, float procent)
        {
            List<float> end_result = new List<float> ();
            float result = number * (procent / 100);
            end_result.Add(result);
            return end_result;
        }
    }
}
