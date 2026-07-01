using System;
using System.Collections.Generic;
using MinimumSpanningTree.Models;

namespace MinimumSpanningTree.Algorithms
{
    public interface IMSTAlgorithm
    {
        (List<Edge> mstEdges, int totalWeight) FindMST(Graph grahp);
        string Name { get; }
    }
}
