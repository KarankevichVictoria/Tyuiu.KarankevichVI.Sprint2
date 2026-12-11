using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.KarankevichVI.Sprint2.Task6.V12.Lib
{
    public class DataService : ISprint2Task6V12
    {
        public string FindDateOfPreviousDay(int g, int m, int n)
        {
            int prevDay, prevMonth, prevYear;

            if (n > 1)
            {
                prevDay = n - 1;
                prevMonth = m;
                prevYear = g;
            }
            else
            {
                prevMonth = (m == 1) ? 12 : m - 1;
                prevYear = (m == 1) ? g - 1 : g;

                prevDay = prevMonth switch
                {
                    1 or 3 or 5 or 7 or 8 or 10 or 12 => 31,
                    4 or 6 or 9 or 11 => 30,
                    2 => 29,
                    _ => throw new ArgumentException($"Некорректный номер месяца: {m}")
                };
            }

            string dayStr = prevDay < 10 ? "0" + prevDay : prevDay.ToString();
            string monthStr = prevMonth < 10 ? "0" + prevMonth : prevMonth.ToString();

            return $"{dayStr}.{monthStr}.{prevYear}";
        }
    }
}