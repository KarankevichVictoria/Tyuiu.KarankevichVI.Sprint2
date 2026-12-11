// See https://aka.using Tyuiu.KarankevichVI.Sprint2.Task0.V17.Lib;

using Tyuiu.KarankevichVI.Sprint2.Task0.V17.Lib;

DataService ds = new DataService();

int x = 1065;
int y = 755;
bool[] res = new bool[6];
res = ds.GetCompareOperations(x, y);

Console.Title = "Спринт #2 | Выполнил: Каранкевич В. И. | ИСПб-26-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #2                                                               *");
Console.WriteLine("* Тема: Операции сравнения                                                *");
Console.WriteLine("* Задание #0                                                              *");
Console.WriteLine("* Вариант #17                                                             *");
Console.WriteLine("* Выполнил: Каранкевич В. И. | ИСПб-26-1                                  *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Написать программу из операций сравнений и арифметических выражений,    *");
Console.WriteLine("* которая вернет логическую последовательность (массив):                  *");
Console.WriteLine("* (True, False, False, False, False, False), при x = 1065, y = 755        *");
Console.WriteLine("*                                                                         *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("X = " + x);
Console.WriteLine("Y = " + y);
Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

for (int i = 0; i < 6; i++)
{
    Console.WriteLine(res[i]);
}

Console.ReadKey();