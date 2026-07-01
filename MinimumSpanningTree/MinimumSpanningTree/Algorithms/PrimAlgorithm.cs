using System;
using System.Collections.Generic;
using System.Linq;
using MinimumSpanningTree.Models;

namespace MinimumSpanningTree.Algorithms
{
    public class PrimAlgorithm : IMSTAlgorithm
    {
        public string Name => "Алгоритм Прима";

        public (List<Edge> mstEdges, int totalWeight) FindMST(Graph graph)
        {
            var mstEdges = new List<Edge>();
            int totalWeight = 0;

            // Множество посещённых вершин
            var visited = new HashSet<string>();

            // Приоритетная очередь для рёбер
            var priorityQueue = new PriorityQueue<Edge, int>();

            // Начинаем с первой вершины
            string startVertex = graph.Vertices[0].Name;
            visited.Add(startVertex);

            // Добавляем все рёбра из стартовой вершины
            foreach (var edge in graph.Edges.Where(e => e.Vertex1 == startVertex || e.Vertex2 == startVertex))
            {
                priorityQueue.Enqueue(edge, edge.Weight);
            }

            // Основной цикл
            while (priorityQueue.Count > 0 && visited.Count < graph.Vertices.Count)
            {
                var edge = priorityQueue.Dequeue();

                // Определяем, какая вершина новая
                string newVertex = null;
                if (visited.Contains(edge.Vertex1) && !visited.Contains(edge.Vertex2))
                    newVertex = edge.Vertex2;
                else if (visited.Contains(edge.Vertex2) && !visited.Contains(edge.Vertex1))
                    newVertex = edge.Vertex1;

                if (newVertex == null)
                    continue;

                // Добавляем ребро в остов
                mstEdges.Add(edge);
                totalWeight += edge.Weight;
                visited.Add(newVertex);

                // Добавляем новые рёбра из добавленной вершины
                foreach (var newEdge in graph.Edges.Where(e =>
                    (e.Vertex1 == newVertex || e.Vertex2 == newVertex) &&
                    !(visited.Contains(e.Vertex1) && visited.Contains(e.Vertex2))))
                {
                    priorityQueue.Enqueue(newEdge, newEdge.Weight);
                }
            }

            return (mstEdges, totalWeight);
        }
    }
}