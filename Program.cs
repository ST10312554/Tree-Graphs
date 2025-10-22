using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BFS_DFS_Graph
{
    internal class Program
    {
        static void Main(string[] args)
        {

            {
                Graph graph = new Graph();

                Console.WriteLine("Add Vertices (type 'done' to finish)");
                string vertexInput;
                do
                {
                    Console.Write("Enter vertex name: ");
                    vertexInput = Console.ReadLine();
                    if (vertexInput.ToLower() != "done")
                    {
                        graph.AddVertex(vertexInput);
                    }
                } while (vertexInput.ToLower() != "done");

                Console.WriteLine("\nAdd Edges (type 'done' for source to finish)");
                string sourceInput, destinationInput;
                do
                {
                    Console.Write("Enter source vertex (or 'done'): ");
                    sourceInput = Console.ReadLine();
                    if (sourceInput.ToLower() != "done")
                    {
                        Console.Write("Enter destination vertex: ");
                        destinationInput = Console.ReadLine();
                        graph.AddEdge(sourceInput, destinationInput);
                    }
                } while (sourceInput.ToLower() != "done");

                Console.WriteLine("\nChoose Traversal");
                Console.Write("Enter start vertex for traversal: ");
                string startVertex = Console.ReadLine();

                Console.Write("Choose traversal type (BFS/DFS): ");
                string traversalType = Console.ReadLine().ToUpper();

                switch (traversalType)
                {
                    case "BFS":
                        graph.BFS_Traversal(startVertex);
                        break;
                    case "DFS":
                        graph.DFS_Traversal(startVertex);
                        break;
                    default:
                        Console.WriteLine("Invalid traversal type. Please choose BFS or DFS.");
                        break;
                }
            }
        }
    }
}
