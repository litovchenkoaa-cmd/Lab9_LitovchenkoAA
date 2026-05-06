using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConverterProject
{
    public static class Converter
    {
        public static int Do(float x)
        {
            if (x > 100.0f)
                return 1000;

            if (x < -200.0f)
                return -2000;

            if (x >= 0.0f && x <= 100.0f)
            {
                
                int lastDigit = Math.Abs((int)(x * 10) % 10);
                if (lastDigit == 5)
                    throw new ArgumentException();

                return (int)x;
            }

            // -200 <= x < 0
            return (int)x - 5;
        }
    }
}
