using Airline;
using System;
using System.Collections.Generic;

public class Graph
{
    private Dictionary<string, List<Flight>> adjacencyList;

    public Graph()
    {
        adjacencyList = new Dictionary<string, List<Flight>>();
    }

    public void AddFlight(Flight flight)
    {
        // Defensive check to avoid null keys
        if (string.IsNullOrEmpty(flight.Source) || string.IsNullOrEmpty(flight.Destination))
            throw new ArgumentException("Source and destination cannot be null or empty.");

        if (!adjacencyList.ContainsKey(flight.Source))
            adjacencyList[flight.Source] = new List<Flight>();

        adjacencyList[flight.Source].Add(flight);
    }

    public (List<string> path, int cost) FindCheapestRoute(string start, string end)
    {
        var costDict = new Dictionary<string, int>();//cost from source to destination.

        var parentMap = new Dictionary<string, string>();//source  and destination. source is parent

        var visited = new HashSet<string>();//all the visited cities

        var priorityQueue = new PriorityQueue<string, int>();//compare cost between two cities 


        foreach (var city in adjacencyList.Keys)
            costDict[city] = int.MaxValue;

        costDict[start] = 0;//delhi to delhi 
        priorityQueue.Enqueue(start, 0);//(delhi,0)

        while (priorityQueue.Count > 0)//1>0
        {
            var currentCity = priorityQueue.Dequeue();//delhi

            if (visited.Contains(currentCity))//no city
                continue;

            visited.Add(currentCity);//delhi

            if (!adjacencyList.ContainsKey(currentCity))//false
                continue;

            foreach (var flight in adjacencyList[currentCity])//delhi
            {
                int newCost = costDict[currentCity] + flight.Cost;//0+3000(delhi to mumbai)

                if (newCost < costDict.GetValueOrDefault(flight.Destination, int.MaxValue))
                {
                    costDict[flight.Destination] = newCost;//mumbai=3000;
                    parentMap[flight.Destination] = currentCity;//d1elhi;
                    priorityQueue.Enqueue(flight.Destination, newCost);//mumbai,3000
                }
            }
        }

        var path = new List<string>();
        string current = end;//banglore

        while (current != null && parentMap.ContainsKey(current))
        {
            path.Insert(0, current);//banglore
            current = parentMap[current];//mumbai;
        }

        if (current == start)
            path.Insert(0, start);
        else
            return (new List<string>(), -1); // No path found

        return (path, costDict[end]);
    }
}
