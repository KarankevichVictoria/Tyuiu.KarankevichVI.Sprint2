using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.KarankevichVI.Sprint2.Task2.V22.Lib
{
    public class DataService : ISprint2Task2V22
    {
        public bool CheckDotInShadedArea(int x, int y)
        {
            bool res;

            if (((x >= 3) && (x <= 5) && (y >= 3) && (y <= 11)) ||
                ((x == 2) && (y == 7)) ||
                ((x >= 9) && (x <= 11) && (y >= 3) && (y <= 4)) ||
                ((x >= 6) && (x <= 12) && (y >= 5) && (y <= 7)) ||
                ((x >= 9) && (x <= 10) && (y >= 8) && (y <= 11)) ||
                ((x == 12) && (y >= 8) && (y <= 11)) ||
                ((x >= 4) && (x <= 8) && (y == 14)))
            {
                res = true;
            }
            else
            {
                res = false;
            }

            return res;
        }
    }
}