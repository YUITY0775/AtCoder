using System;
using System.Linq;

namespace B;

/*
https://atcoder.jp/contests/abc487/tasks/abc487_b
*/

class Program
{
    static void Main(string[] args)
    {
        var inputs = Console.ReadLine()!.Split().Select(int.Parse).ToArray();
        (decimal satisfaction, int satisfactionBorder) = (inputs[0], inputs[1]);
        
        /*
        初項が a で公比が r の等比数列の第 k 項までの和を求める以下の公式を利用する。
        S(k) = a(r^k - 1)/(r - 1)
        また、S(k) が B 以上になるような A が存在する条件は、
        上記公式を式変形した 2^k >= 2A/(2A - B) を満たす k が存在することである。
        */

        // 条件を満たすものがないときは -1 を出力して終了する。
        if (satisfaction * 2 - satisfactionBorder <= 0)
        {
            Console.WriteLine(-1);
            return;
        }

        // 条件を満たすものがあるときはループで解答を求める。
        int result = 0;
        int powTwo = 1;
        while (satisfaction * 2 > powTwo * (satisfaction * 2 - satisfactionBorder))
        {
            result++;
            powTwo *= 2;
        }

        Console.WriteLine(result);
    }
}
