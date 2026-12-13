using System;
using System.Collections.Generic;
using System.Linq;

namespace E;

/*
https://atcoder.jp/contests/abc485/tasks/abc485_e
*/

class Program
{
    static void Main(string[] args)
    {
        var inputs = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
        (int citiesCount, int roadsCount) = (inputs[0], inputs[1]);

        /*
        幅優先探索で都市 1 から都市 N に辿り着くことができるか判定する。
        ただし、同じ色で塗られた道路を 2 回続けて通ってはいけないため、探索の際に前回通った道路の色を記録する。
        また、ある都市に到達できる道路のうち距離が短い順で上位 2 色を保持し、経路の漏れを防ぐ必要がある。
        */

        var cities = Enumerable.Range(0, citiesCount).Select(id => new City(id)).ToArray();
        for (int i = 0; i < roadsCount; i++)
        {
            var roadInfos = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
            (int from, int to, int color) = (roadInfos[0] - 1, roadInfos[1] - 1, roadInfos[2]);
            cities[from].AddRoad(new Road(to, color));
        }

        // BFS で都市 1 から都市 N に辿り着くことができるか判定する。
        int result = -1;
        var queue = new Queue<(int CityId, int LastColor, int Distance)>();
        queue.Enqueue((0, -1, 0));
        while (queue.Count > 0)
        {
            var (cityId, lastColor, distance) = queue.Dequeue();
            if (cityId == citiesCount - 1)
            {
                result = distance;
                break;
            }

            foreach (var road in cities[cityId].Roads)
            {
                // 同じ色の道路を 2 回続けて通ることはできない。
                if (road.Color == lastColor) continue;

                // すでに上位の道順が存在している場合は、探索の必要がない。
                if (!cities[road.To].TopTwoRoutes.TryUpdateRoute(road.Color, distance + 1)) continue;

                queue.Enqueue((road.To, road.Color, distance + 1));
            }
        }
        
        Console.WriteLine(result);
    }
}

/// <summary>
/// 都市を表すクラス
/// </summary>
internal class City
{
    /// <summary>
    /// 都市の ID
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// 都市から出る道路
    /// </summary>
    public List<Road> Roads { get; } = new List<Road>();

    /// <summary>
    /// 都市に到達できる道路のうち、都市 1 からの距離が短い順の上位 2 色
    /// </summary>
    public TopTwoRoutes TopTwoRoutes { get; } = new TopTwoRoutes();

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public City(int id) => this.Id = id;

    /// <summary>
    /// 都市から出る道路を追加する。　
    /// </summary>
    public void AddRoad(Road road) => this.Roads.Add(road);
}

/// <summary>
/// 都市に到達できる道路のうち、探索開始地点からの距離が短い順で上位 2 色を保持するクラス
/// </summary>
internal class TopTwoRoutes
{
    /// <summary>
    /// 探索開始地点からの距離が 1 番目に短い色と距離
    /// </summary>
    public (int Color, int Distance) First { get; private set; } = new (-1, int.MaxValue);

    /// <summary>
    /// 探索開始地点からの距離が 2 番目に短い色と距離
    /// </summary>
    public (int Color, int Distance) Second { get; private set; } = new (-1, int.MaxValue);

    /// <summary>
    /// 与えられた色と距離で、上位 2 色の情報を更新する。
    /// </summary>
    public bool TryUpdateRoute(int color, int distance)
    {   
        // 更新が必要ないならスキップする。
        if (distance >= this.Second.Distance) return false;

        if (distance < this.First.Distance)
        {
            // 1 位の距離が更新される場合は、2 位の距離を 1 位の距離に更新する。
            if (color != this.First.Color) this.Second = this.First;
            this.First = (color, distance);
        }
        else
        {
            // 2 位の距離が更新される場合は、1 位の距離はそのままにする。
            if (color == this.First.Color) return false;
            this.Second = (color, distance);
        }
        return true;
    }
}

/// <summary>
/// 道路を表すクラス
/// </summary>
internal class Road
{
    /// <summary>
    /// 到着点
    /// </summary>
    public int To { get; }

    /// <summary>
    /// 色
    /// </summary>
    public int Color { get; }

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public Road(int to, int color)
    {
        this.To = to;
        this.Color = color;
    }
}