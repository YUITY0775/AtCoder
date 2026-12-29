using System;
using System.Linq;

namespace B;

/*
https://atcoder.jp/contests/abc485/tasks/abc485_b
*/

class Program
{
    static void Main(string[] args)
    {
        var inputs = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
        int faucetsCount = inputs[0];

        var aquariumInfo = new string[faucetsCount];
        for (int i = 0; i < faucetsCount; i++)
        {
            aquariumInfo[i] = Console.ReadLine()!;
        }

        /*
        蛇口と排水管のいずれか 1 つのみが詰まっているため、行と列のいずれかがすべて x になるものが 1 つだけある。
        その行または列のインデックスを取得し、詰まっている蛇口または排水管の位置を特定する。
        */

        // 蛇口が詰まっているとき
        for (int i = 0; i < aquariumInfo.Length; i++)
        {
            if (aquariumInfo[i].Any(c => c != 'x')) continue;
            Console.WriteLine($"Faucet {i + 1}");
            return;
        }

        // 排水管が詰まっているとき
        for (int i = 0; i < aquariumInfo[0].Length; i++)
        {
            if (aquariumInfo[0][i] != 'x') continue;
            Console.WriteLine($"Drain {i + 1}");
            return;
        }
    }
}
