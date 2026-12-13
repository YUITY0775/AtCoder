using System;
using System.Linq;

namespace A;

/*
https://atcoder.jp/contests/abc485/tasks/abc485_a
*/

class Program
{
    static void Main(string[] args)
    {
        var inputs = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
        int marketPos = inputs[0];
        int stationPos = inputs[1];

        Console.WriteLine(marketPos * stationPos > 0 ? "Yes" : "No");
    }
}
