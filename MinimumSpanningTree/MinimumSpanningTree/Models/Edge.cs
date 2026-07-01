using System;
using System.Collections.Generic;
using System.Text;

namespace MinimumSpanningTree.Models
{
    public class Edge
    {
        public string Vertex1 { get; set; }
        public string Vertex2 { get; set; }
        public int Weight { get; set; }
        public bool IsInMST { get; set; } = false;

        public Edge(string v1, string v2, int weight)
        {
            Vertex1 = v1;
            Vertex2 = v2;
            Weight = weight;
        }

        public override string ToString()
        {
            return $"{Vertex1} - {Vertex2} ({Weight})";
        }
    }
}
