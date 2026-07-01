using System;
using System.Collections.Generic;
using System.Linq;
using MinimumSpanningTree.Models;

namespace MinimumSpanningTree.Algorithms
{
    public class KruskalAlgorithm : IMSTAlgorithm
    {
        public string Name => "Алгоритм Краскала";

        public (List<Edge> mstEdges, int totalWeight) FindMST(Graph graph)
        {
            var mstEdges = new List<Edge>();
            int totalWeight = 0;

            // Сортируем рёбра по весу
            var sortedEdges = graph.Edges.OrderBy(e => e.Weight).ToList();

            // Инициализация DSU (Disjoint Set Union)
            var parent = new Dictionary<string, string>();
            var rank = new Dictionary<string, int>();

            foreach (var vertex in graph.Vertices)
            {
                parent[vertex.Name] = vertex.Name;
                rank[vertex.Name] = 0;
            }

            // Функция Find с сжатием пути
            string Find(string x)
            {
                if (parent[x] != x)
                    parent[x] = Find(parent[x]);
                return parent[x];
            }

            // Функция Union по рангу
            void Union(string x, string y)
            {
                string rootX = Find(x);
                string rootY = Find(y);

                if (rootX == rootY) return;

                if (rank[rootX] < rank[rootY])
                    parent[rootX] = rootY;
                else if (rank[rootX] > rank[rootY])
                    parent[rootY] = rootX;
                else
                {
                    parent[rootY] = rootX;
                    rank[rootX]++;
                }
            }

            // Основной цикл алгоритма
            foreach (var edge in sortedEdges)
            {
                if (Find(edge.Vertex1) != Find(edge.Vertex2))
                {
                    mstEdges.Add(edge);
                    totalWeight += edge.Weight;
                    Union(edge.Vertex1, edge.Vertex2);
                }
            }

            return (mstEdges, totalWeight);
        }
    }
}