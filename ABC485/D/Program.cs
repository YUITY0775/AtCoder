using System;
using System.Linq;

namespace D;

/*
https://atcoder.jp/contests/abc485/tasks/abc485_d
*/

class Program
{
    static void Main(string[] args)
    {
        _ = Console.ReadLine();
        string origin = Console.ReadLine()!;

        /*
        文字列を 3 分割したときの真ん中の区間のみに着目すればよい。
        左端と右端のそれぞれの方向から、ABC をすべて含む部分列のうち最短となるものを文字列から除外し、
        残った文字列に対して尺取り法で走査することで、すべてのパターンを数えあげることができる。
        */

        // 左右部分を取り除く。
        string abc = "";
        int startIndex = GetLastIndexOfABC(origin) + 1;
        var reverseText = new string(origin.Reverse().ToArray());
        int endIndex = reverseText.Length - 1 - (GetLastIndexOfABC(reverseText));
        if (0 <= startIndex && startIndex < endIndex && endIndex <= origin.Length)
        {
            abc = origin.Substring(startIndex, endIndex - startIndex);
        }

        // パターンを数えあげた結果を出力する。
        Console.WriteLine(CountABCPatterns(abc));
    }

    /// <summary>
    /// 与えられた文字列について、ABC をすべて含む部分列のパターンがいくつあるかを返す。
    /// </summary>
    private static long CountABCPatterns(string text)
    {
        // 尺取り法で ABC をすべて含む部分列のパターンを数えあげる。
        int right = 0;
        long result = 0;
        var counter = new ABCCounter();
        for (int left = 0; left < text.Length; left++)
        {
            // ABC をすべて含む部分列になるまで右区間を広げる。
            while (right < text.Length && !counter.ExistsABC())
            {
                counter.Add(text[right]);
                right++;
            }
            
            // 右端まで到達しても ABC をすべて含む部分列にならなかった場合は終了する。
            if (!counter.ExistsABC()) break;

            // ABC をすべて含む部分列のパターンを数えあげる。
            result += text.Length - right + 1;
            counter.Remove(text[left]);
        }
        return result;
    }

    /// <summary>
    /// 与えられた文字列について、ABC の各文字がそれぞれ 1 文字以上含まれる最短の区間の終了位置の index を返す。
    /// なお、区間は文字列の先頭から始まる区間で判定し、該当する index が存在しないときは -1 を返す。
    /// </summary>
    private static int GetLastIndexOfABC(string text)
    {
        int index = -1;
        var counter = new ABCCounter();
        while(!counter.ExistsABC())
        {
            if (text.Length - 1 <= index) return -1;
            index++;
            counter.Add(text[index]);
        }
        return index;
    }
}

/// <summary>
/// ABC の数を把握するクラス
/// </summary>
internal class ABCCounter
{
    /// <summary>
    /// ABC の数を管理するための配列
    /// </summary>
    private readonly int[] _counter = new int[3];

    /// <summary>
    /// 与えられた文字が ABC のいずれかであるか判定する
    /// </summary>
    private static bool IsABC(char alphabet) => alphabet - 'C' <= 0 && 0 <= alphabet - 'A';

    /// <summary>
    /// 文字を追加する
    /// </summary>
    public void Add(char alphabet)
    {
        if (!IsABC(alphabet)) return;
        _counter[alphabet - 'A']++;
    }

    /// <summary>
    /// 文字を削除する
    /// </summary>
    public void Remove(char alphabet)
    {
        if (!IsABC(alphabet)) return;
        _counter[alphabet - 'A'] = Math.Max(0, --_counter[alphabet - 'A']);
    }

    /// <summary>
    /// ABC がそれぞれ 1 つ以上含まれているか判定する
    /// </summary>
    public bool ExistsABC() => _counter[0] * _counter[1] * _counter[2] > 0;
}
