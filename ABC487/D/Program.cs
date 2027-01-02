using System;
using System.Collections.Generic;
using System.Linq;

namespace D;

/*
https://atcoder.jp/contests/abc487/tasks/abc487_d
*/

class Program
{
    static void Main(string[] args)
    {
        var figureInfos = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
        (int srcPointsCount, int dstPointsCount) = (figureInfos[0], figureInfos[1]);
        var srcPoints = new List<Point>();
        for (int i = 0; i < srcPointsCount; i++)
        {
            var pointInfo = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
            srcPoints.Add(new Point(pointInfo[0] - 1, pointInfo[1] - 1));
        }
        var dstPoints = new List<Point>();
        for (int i = 0; i < dstPointsCount; i++)
        {
            var pointInfo = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
            dstPoints.Add(new Point(pointInfo[0] - 1, pointInfo[1] - 1));
        }

        var srcFigure = new Figure(srcPoints);
        var dstFigure = new Figure(dstPoints);

        /*
        図形の点集合を、行番号優先で行番号と列番号の昇順で見たときの最小要素と最大要素を保持しておく。
        点集合うち、最小要素と最大要素を基点として、図形を平行移動することでもう一方に重ねられるか判定する。
        */
        if (!dstFigure.TryCreateFrom(srcFigure, out var moveInfos))
        {
            Console.WriteLine(-1);
            return;
        }
        Console.WriteLine(moveInfos.Count);
        for (int i = 0; i < moveInfos.Count; i++)
        {
            Console.WriteLine(moveInfos[i].Row + " " + moveInfos[i].Col);
        }
    }
}

/// <summary>
/// 点からなる図形
/// </summary>
internal class Figure
{
    /// <summary>
    /// 重複を除いた点集合
    /// </summary>
    private readonly ISet<Point> _uniquePoints;

    /// <summary>
    /// 点集合のうち行番号が最小のものの中で列番号が最小のもの
    /// </summary>
    public Point First { get; } = new Point(int.MaxValue, int.MaxValue);

    /// <summary>
    /// 点集合のうち行番号が最大のものの中で列番号が最大のもの
    /// </summary>
    public Point Last { get; } = new Point(int.MinValue, int.MinValue);

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public Figure(IEnumerable<Point> points)
    {
        ArgumentNullException.ThrowIfNull(points);
        _uniquePoints = points.ToHashSet();
        foreach (var p in _uniquePoints)
        {
            if (p.Row < this.First.Row || (p.Row == this.First.Row && p.Col < this.First.Col))
            {
                this.First = p;
            }
            if (p.Row > this.Last.Row || (p.Row == this.Last.Row && p.Col > this.Last.Col))
            {
                this.Last = p;
            }
        }
    }

    /// <summary>
    /// 与えられた点が図形に含まれているかどうか。
    /// </summary>
    public bool Contains(Point point) => _uniquePoints.Contains(point);

    /// <summary>
    /// 与えられた図形を平行移動する操作を 2 回おこなうことで、自身と同じ図形を構築できるか判定する。
    /// 構築できる場合は、その時の移動情報を出力する。
    /// </summary>
    public bool TryCreateFrom(Figure other, out List<(int Row, int Col)> moveInfos)
    {
        moveInfos = new List<(int, int)>();
        if (other._uniquePoints.Count > this._uniquePoints.Count) return false;

        // 最後に過不足なく構築できているかをチェックするために、構築済みの点集合を管理しておく。
        var buildPoints = new HashSet<Point>();

        // 各図形の最初の点から移動量を求める。
        (int RowDiff, int ColDiff) moveInfo = new(this.First.Row - other.First.Row, this.First.Col - other.First.Col);
        foreach (var point in other._uniquePoints)
        {
            var moved = point.Move(moveInfo.RowDiff, moveInfo.ColDiff);
            if (!this.Contains(moved)) return false;
            buildPoints.Add(moved);
        }
        moveInfos.Add(moveInfo);

        // 各図形の最後の点から移動量を求める。
        moveInfo = new(this.Last.Row - other.Last.Row, this.Last.Col - other.Last.Col);
        foreach (var point in other._uniquePoints)
        {
            var moved = point.Move(moveInfo.RowDiff, moveInfo.ColDiff);
            if (!this.Contains(moved)) return false;
            buildPoints.Add(moved);
        }
        moveInfos.Add(moveInfo);

        // 最終的に構築された点集合が等価であれば平行移動で自身が構築できると判断できる。
        return this._uniquePoints.SetEquals(buildPoints);
    }
}

/// <summary>
/// 点
/// </summary>
internal readonly struct Point : IEquatable<Point>
{
    /// <summary>
    /// 行番号
    /// </summary>
    public int Row { get; }

    /// <summary>
    /// 列番号
    /// </summary>
    public int Col { get; }

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public Point(int row, int col)
    {
        this.Row = row;
        this.Col = col;
    }

    /// <summary>
    /// 与えられた点から指定座標分移動した点を返す。
    /// </summary>
    public Point Move(int rowDiff, int colDiff)
        => new Point(this.Row + rowDiff, this.Col + colDiff);

    /// <summary>
    /// Point の同値判定をおこなう。
    /// </summary>
    public bool Equals(Point other) => this.Row == other.Row && this.Col == other.Col;

    /// <summary>
    /// オブジェクトの同値判定をおこなう。
    /// </summary>
    public override bool Equals(object? obj) => obj is Point other && this.Equals(other);

    /// <summary>
    /// ハッシュコードを返す。
    /// </summary>
    public override int GetHashCode() => HashCode.Combine(this.Row, this.Col);
}
