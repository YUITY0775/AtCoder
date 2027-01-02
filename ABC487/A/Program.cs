using System;
using System.Linq;

namespace A;

/*
https://atcoder.jp/contests/abc487/tasks/abc487_a
*/

class Program
{
    static void Main(string[] args)
    {
        var input = Console.ReadLine()!.Split().Select(int.Parse).ToArray();
        (int inchHeight, int centiHeight) = (input[0], input[1]);
        Console.WriteLine(InchToCenti(inchHeight) > centiHeight ? "A" : "B");
    }

    /// <summary>
    /// インチをセンチメートルに変換する。
    /// </summary>
    static decimal InchToCenti(decimal inch) => inch * 2.54m;
}
