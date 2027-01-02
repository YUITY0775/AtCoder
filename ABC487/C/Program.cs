using System;
using System.Collections.Generic;
using System.Linq;

namespace C;

/*
https://atcoder.jp/contests/abc487/tasks/abc487_c
*/

class Program
{
    static void Main(string[] args)
    {
        int size = int.Parse(Console.ReadLine()!);
        var melonBreadPieces = new MelonBreadPiece[size, size];
        for (int i = 0; i < size; i++)
        {
            var hardnessInfo = Console.ReadLine()!.Split().Select(int.Parse).ToArray();
            for (int j = 0; j < size; j++)
            {
                melonBreadPieces[i, j] = new MelonBreadPiece(i, j, hardnessInfo[j]);
            }
        }
        var melonBread = new MelonBread(melonBreadPieces);

        // メロンパンの左上から右下への最短経路を幅優先探索で求める。
        int result = -1;
        if (melonBread.TryEatPiecesFromStartToEnd(0, 0, size - 1, size - 1, out int eatenCount)) result = eatenCount;
        Console.WriteLine(result);
    }
}

/// <summary>
/// メロンパン
/// </summary>
internal class MelonBread
{
    private static readonly (int, int)[] DIRECTIONS = new (int, int)[] { (1, 0), (-1, 0), (0, 1), (0, -1) };
    /// <summary>
    /// メロンパンのかけらの集合
    /// </summary>
    private readonly MelonBreadPiece[,] _pieces;

    /// <summary>
    /// 行数
    /// </summary>
    public int Height => _pieces.GetLength(0);

    /// <summary>
    /// 列数
    /// </summary>
    public int Width => _pieces.GetLength(1);

    /// <summary>
    /// インデクサ
    /// </summary>
    public MelonBreadPiece this[int row, int col] => _pieces[row, col];

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public MelonBread(MelonBreadPiece[,] pieces)
    {
        ArgumentNullException.ThrowIfNull(pieces);
        _pieces = (MelonBreadPiece[,])pieces.Clone();
    }

    /// <summary>
    /// 指定位置のメロンパンのかけらを食べることができるか判定し、食べられた場合は対象のかけら情報を出力する。
    /// </summary>
    private bool TryEatPiece(int row, int col, Func<int, bool> condition, out MelonBreadPiece? eatenPiece)
    {
        eatenPiece = null;
        if (row < 0 || this.Height <= row) return false;
        if (col < 0 || this.Width <= col) return false;
        if (_pieces[row, col].IsEaten) return false;
        if (condition == null || !condition.Invoke(_pieces[row, col].Hardness)) return false;
        eatenPiece = _pieces[row, col];
        eatenPiece.MarkAsEaten();
        return true;
    } 

    /// <summary>
    /// 開始位置と終了位置を受け取り、開始位置から終了位置まで途切れることなくメロンパンのかけらを
    /// 食べることができるか判定する。
    /// 食べられる場合は開始位置から終了位置までに食べられるかけらの数を出力する。
    /// </summary>
    public bool TryEatPiecesFromStartToEnd(int startRow, int startCol, int endRow, int endCol, out int eatenCount)
    {
        var queue = new Queue<(MelonBreadPiece Piece, int MoveCount)>();
        _pieces[startRow, startCol].MarkAsEaten();
        queue.Enqueue((_pieces[startRow, startCol], 1));
        eatenCount = -1;

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            // 終了位置に到達した場合は結果を返して終了する。
            if (current.Piece.Row == endRow && current.Piece.Col == endCol)
            {
                eatenCount = current.MoveCount;
                return true;
            }

            foreach (var (row, col) in DIRECTIONS)
            {
                int nextRow = current.Piece.Row + row;
                int nextCol = current.Piece.Col + col;
                bool condition(int x)
                {
                    if (current.MoveCount % 2 == 0) return x > current.Piece.Hardness;
                    return x < current.Piece.Hardness;
                }

                if (!TryEatPiece(nextRow, nextCol, condition, out MelonBreadPiece? eatenPiece) || eatenPiece == null) continue;
                queue.Enqueue((eatenPiece, current.MoveCount + 1));
            }
        }
        // 終了位置に到達できなかったときは false を返して終了する。
        return false;
    }
}

/// <summary>
/// メロンパンのかけら
/// </summary>
internal class MelonBreadPiece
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
    /// 硬さ
    /// </summary>
    public int Hardness { get; }

    /// <summary>
    /// すでに食べられているかどうか
    /// </summary>
    public bool IsEaten { get; private set; }

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public MelonBreadPiece(int row, int col, int hardness)
    {
        this.Row = row;
        this.Col = col;
        this.Hardness = hardness;
    }

    /// <summary>
    /// 食べられたことを記録する。
    /// </summary>
    public void MarkAsEaten() => this.IsEaten = true;
}
