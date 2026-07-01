using System;
using System.Collections.Generic;
using System.Text;

namespace MinimumSpanningTree.Models
{
    public class Graph
    {
        public List<Vertex> Vertices { get; set; } = new List<Vertex>();
        public List<Edge> Edges { get; set; } = new List<Edge>();

        public void AddVertex(string name, System.Drawing.Point location)
        {
            if (!Vertices.Exists(v => v.Name == name))
                Vertices.Add(new Vertex(name, location));
        }

        public void AddEdge(string v1, string v2, int weight)
        {
            if (!Edges.Exists(e =>
                (e.Vertex1 == v1 && e.Vertex2 == v2) ||
                (e.Vertex1 == v2 && e.Vertex2 == v1)))
            {
                Edges.Add(new Edge(v1, v2, weight));
            }
        }

        public void ClearMST()
        {
            foreach (var edge in Edges)
                edge.IsInMST = false;
        }
    }
}