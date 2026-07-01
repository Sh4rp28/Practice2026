using System;
using System.Collections.Generic;
using System.Text;

namespace MinimumSpanningTree.Models
{
    public class Vertex
    {
        public string Name { get; set; }
        public Point Location { get; set; }

        public Vertex(string name, Point location)
        {
            Name = name;
            Location = location;
        }
    }
}
