using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.KarankevichVI.Sprint2.Task0.V17.Lib
{
    public class DataService : ISprint2Task0V17
    {
        public bool[] GetCompareOperations(int x, int y)
        {
            bool[] res = new bool[6];

            res[0] = x - 310 == y;
            res[1] = x - 310 != y;
            res[2] = x < y;
            res[3] = x - 500 > y;
            res[4] = x <= y;
            res[5] = x - 500 >= y;

            return res;
        }
    }
}