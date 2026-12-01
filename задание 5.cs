using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    const int INF = int.MaxValue / 2;

    static void Main()
    {
        string[] first = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(first[0]);
        int m = int.Parse(first[1]);
        int k = int.Parse(first[2]);
        int c = int.Parse(first[3]);

        int[] cities = (Console.ReadLine() ?? "")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToArray();

        // список смежности: adj[v] — пары (сосед, время)
        var adj = new List<(int to, int time)>[n + 1];
        for (int i = 0; i <= n; i++) adj[i] = new List<(int, int)>();

        for (int i = 0; i < m; i++)
        {
            string[] parts = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int u = int.Parse(parts[0]);
            int v = int.Parse(parts[1]);
            int t = int.Parse(parts[2]);

            adj[u].Add((v, t));
            adj[v].Add((u, t)); // дороги двусторонние
        }

        long[] dist = Dijkstra(n, adj, c);

        // собираем пары (время, номер города) и сортируем по времени,
        // при равенстве — по номеру города (для однозначности ответа)
        var result = cities
            .Select(city => (time: dist[city], city))
            .OrderBy(pair => pair.time)
            .ThenBy(pair => pair.city);

        foreach (var (time, city) in result)
            Console.WriteLine($"{city} {time}");
    }

    // Дейкстра O(N^2 + M) — на этих ограничениях её достаточно
    static long[] Dijkstra(int n, List<(int to, int time)>[] adj, int start)
    {
        long[] dist = new long[n + 1];
        bool[] used = new bool[n + 1];

        for (int i = 0; i <= n; i++) dist[i] = INF;
        dist[start] = 0;

        for (int step = 0; step < n; step++)
        {
            // ищем непосещённую вершину с минимальным расстоянием
            int u = -1;
            for (int v = 1; v <= n; v++)
                if (!used[v] && (u == -1 || dist[v] < dist[u]))
                    u = v;

            if (u == -1 || dist[u] == INF) break; // оставшиеся недостижимы
            used[u] = true;

            foreach (var (to, time) in adj[u])
            {
                if (dist[u] + time < dist[to])
                    dist[to] = dist[u] + time;
            }
        }

        return dist;
    }
}
