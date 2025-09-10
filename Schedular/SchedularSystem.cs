using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Schedular
{
    class SchedularSystem

    {
        static void Main()
        {
            TaskScheduler scheduler = new TaskScheduler();

            // Input: Add tasks
            scheduler.AddTask("Fix Login Bug", 2);
            scheduler.AddTask("Write Unit Tests", 3);
            scheduler.AddTask("Update Docs", 1);
            scheduler.AddTask("DB Migration", 3);

            // Output: Execution Order
            Console.WriteLine("Execution Order:");
            while (scheduler.HasTasks())
            {
                Task task = scheduler.ExecuteNextTask();
                Console.WriteLine(task.Description);
            }
        }
    }

}
