using System;
using System.Linq;

namespace E;

/*
https://atcoder.jp/contests/abc487/tasks/abc487_e
*/

class Program
{
    static void Main(string[] args)
    {
        var inputs = Console.ReadLine()!.Split(' ').Select(long.Parse).ToArray();
        long divisorA = inputs[0];
        long divisorB = inputs[1];
        long specifiedOrder = inputs[2];

        /*
        10 進数で 9 のみからなる数字は 10^t - 1 とあわらすことができる。
        10^t - 1 のうち、任意の自然数 N で割り切れる最小の数をあらわす t を minN とする。

        A と 10 の最大公約数が 1 以外のときは 10^t - 1 は A の倍数になり得ない。
        A と 10 の最大公約数が 1 のとき、
        B と 10 の最大公約数が 1 以外 => minA の定数倍を探す。
        B と 10 の最大公約数が 1 => minA の定数倍のうち minB の定数倍でないものを探す。
        */

        // 10^t - 1 が、t の値に関わらず A で割り切れない場合
        if (!TryCalcMinimumExponent(divisorA, out long minA))
        {
            Console.WriteLine(-1);
            return;
        }

        // 10^t - 1 が、t の値に関わらず B で割り切れない場合
        if (!TryCalcMinimumExponent(divisorB, out long minB))
        {
            Console.WriteLine(CalcOnlyNineNumberRemainder(minA * specifiedOrder));
            return;
        }

        // 10^t - 1 が、A で割り切れるときは必ず B でも割り切れる場合
        if (CalcGreatestCommonDivisor(minA, minB) == minB)
        {
            Console.WriteLine(-1);
            return;
        }

        /*
        ここに到達するときは、minA の定数倍のうち、minB の定数倍ではないものだけを小さい順に数える必要がある。
        条件を満たす数のうち K 番目に小さい数が、minA の何倍の数かは以下の式で求められる。
        K + (K - 1) / (lcmAB / minA - 1)    ※lcmAB: A と B の最小公倍数
        */
        long lcmAB = CalcLeastCommonMultiple(minA, minB);
        long digit = minA * (specifiedOrder + (specifiedOrder - 1) / (lcmAB / minA - 1));
        Console.WriteLine(CalcOnlyNineNumberRemainder(digit));
    }

    /// <summary>
    /// 10^t - 1 が与えられた数で割り切れるような t のうち最小のものを計算する。
    /// 条件を満たす t が存在しないときは <c>false</c> を返す。
    /// </summary>
    private static bool TryCalcMinimumExponent(long divisor, out long exponent)
    {
        exponent = 0;
        if (CalcGreatestCommonDivisor(divisor, 10) != 1) return false;

        /*
        桁数 t のときの数を S(t) = 10^t - 1 と表すと、桁数 t + 1 のときは S(t + 1) = 10 * S(t) + 9 となる。
        桁あふれを避けるために余りを更新していく方法で考える。
        桁数 t + 1 を A で割ったときの余りについては、r(t + 1) = (10 * r(t) + 9) % A であらわすことができる。
        */

        long remainder = 0;
        while (remainder != 0 || exponent == 0)
        {
            remainder = (10 * remainder + 9) % divisor;
            exponent++;
        }
        return true;
    }

    /// <summary>
    /// 与えられた 2 つの数の最大公約数を計算する。
    /// </summary>
    private static long CalcGreatestCommonDivisor(long numA, long numB)
    {
        long dividend;
        long divisor;
        if (Math.Abs(numA) > Math.Abs(numB))
        {
            (dividend, divisor) = (numA, numB);
        }
        else
        {
            (dividend, divisor) = (numB, numA);
        }

        long remainder = dividend % divisor;
        while (remainder != 0)
        {
            (dividend, divisor) = (divisor, remainder);
            remainder = dividend % divisor;
        }
        return divisor;
    }

    /// <summary>
    /// 与えられた 2 つの数の最小公倍数を計算する。
    /// </summary>
    private static long CalcLeastCommonMultiple(long numA, long numB)
        => numA * numB / CalcGreatestCommonDivisor(numA, numB);

    /// <summary>
    /// 9 のみからなる数のうち、与えられた桁数のものを 998244353 で割った余りを計算する。
    /// </summary>
    private static long CalcOnlyNineNumberRemainder(long digit)
    {
        const long MOD = 998244353;

        // 繰り返し二乗法で求める。
        long result = 1;
        long power = 10;

        while (digit > 0)
        {
            if (digit % 2 == 1)
            {
                result = result * power % MOD;
            }
            power = power * power % MOD;
            digit /= 2;
        }
        return (result - 1 + MOD) % MOD;
    }
}
