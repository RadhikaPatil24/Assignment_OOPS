using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Schedular
{
    class TaskScheduler
    {
        private SortedDictionary<int, Queue<Task>> priorityQueue;
        private int taskCounter = 0;

        public TaskScheduler()
        {
            // Sort descending by priority, so highest comes first
            priorityQueue = new SortedDictionary<int, Queue<Task>>(Comparer<int>.Create((x, y) => y.CompareTo(x)));
        }

        public void AddTask(string description, int priority)
        {
            var task = new Task(++taskCounter, description, priority);
            if (!priorityQueue.ContainsKey(priority))
                priorityQueue[priority] = new Queue<Task>();

            priorityQueue[priority].Enqueue(task);
        }

        public Task PeekNextTask()
        {
            foreach (var queue in priorityQueue.Values)
            {
                if (queue.Count > 0)
                    return queue.Peek();
            }
            return null;
        }

        public Task ExecuteNextTask()
        {
            foreach (var key in priorityQueue.Keys)
            {
                var queue = priorityQueue[key];
                if (queue.Count > 0)
                    return queue.Dequeue();
            }
            return null;
        }

        public bool HasTasks()
        {
            foreach (var queue in priorityQueue.Values)
            {
                if (queue.Count > 0)
                    return true;
            }
            return false;
        }
    }
}
