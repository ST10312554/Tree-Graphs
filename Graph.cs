using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BFS_DFS_Graph
{
    public class Graph
    {
        private Dictionary<string, List<string>> adjacencyList;

        public Graph()
        {
            adjacencyList = new Dictionary<string, List<string>>();
        }

        public void AddVertex(string vertex)
        {
            if (!adjacencyList.ContainsKey(vertex))
            {
                adjacencyList[vertex] = new List<string>();
                Console.WriteLine($"Vertex '{vertex}' added.");
            }
            else
            {
                Console.WriteLine($"Vertex '{vertex}' already exists.");
            }
        }

        public void AddEdge(string source, string destination)
        {
            if (!adjacencyList.ContainsKey(source))
            {
                Console.WriteLine($"Source vertex '{source}' does not exist.");
                return;
            }
            if (!adjacencyList.ContainsKey(destination))
            {
                Console.WriteLine($"Destination vertex '{destination}' does not exist.");
                return;
            }

            adjacencyList[source].Add(destination);
            Console.WriteLine($"Edge from '{source}' to '{destination}' added.");
        }

        public void BFS_Traversal(string startVertex)
        {
            if (!adjacencyList.ContainsKey(startVertex))
            {
                Console.WriteLine($"Start vertex '{startVertex}' does not exist for BFS.");
                return;
            }

            Queue<string> queue = new Queue<string>();
            HashSet<string> visited = new HashSet<string>();

            queue.Enqueue(startVertex);
            visited.Add(startVertex);

            Console.WriteLine("BFS Traversal:");
            while (queue.Count > 0)
            {
                string currentVertex = queue.Dequeue();
                Console.Write($"{currentVertex} ");

                foreach (string neighbor in adjacencyList[currentVertex])
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }
            Console.WriteLine();
        }

        public void DFS_Traversal(string startVertex)
        {
            if (!adjacencyList.ContainsKey(startVertex))
            {
                Console.WriteLine($"Start vertex '{startVertex}' does not exist for DFS.");
                return;
            }

            Stack<string> stack = new Stack<string>();
            HashSet<string> visited = new HashSet<string>();

            stack.Push(startVertex);
            visited.Add(startVertex);

            Console.WriteLine("DFS Traversal:");
            while (stack.Count > 0)
            {
                string currentVertex = stack.Pop();
                Console.Write($"{currentVertex} ");

                foreach (string neighbor in adjacencyList[currentVertex])
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        stack.Push(neighbor);
                    }
                }
            }
            Console.WriteLine();
        }
    }
}
