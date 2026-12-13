using System;
using System.Linq;

namespace C;

/*
https://atcoder.jp/contests/abc485/tasks/abc485_c
*/

class Program
{
    static void Main(string[] args)
    {
        var pointsCount = int.Parse(Console.ReadLine()!);
        var pointsInfo = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();

        const int INFINITY = int.MaxValue / 2;
        var distances = new int[pointsCount];
        distances[0] = INFINITY;

        // 左から右方向に操作して、各点から最も近い異なる色の点までの距離を求める。
        for (int i = 1; i < pointsCount; i++)
        {
            distances[i] = pointsInfo[i] != pointsInfo[i - 1] ? 1 : distances[i - 1] + 1;
        }

        // 右から左方向に操作して、各点から最も近い異なる色の点までの距離を求める。
        for (int i = pointsCount - 2; i >= 0; i--)
        {
            distances[i] = Math.Min(
                distances[i], pointsInfo[i] != pointsInfo[i + 1] ? 1 : distances[i + 1] + 1);
        }

        Console.WriteLine(string.Join(' ', distances));
    }
}
