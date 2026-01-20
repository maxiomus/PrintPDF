using System.Collections.Concurrent;
using System.Collections.Generic;

namespace PrintPDF.Services
{
    public class PrintJobTracker
    {
        private readonly ConcurrentDictionary<string, string> _printJobs = new();
        private readonly ConcurrentDictionary<string, List<Action<string>>> _subscribers = new();

        public void AddJob(string jobId, string status)
        {
            _printJobs[jobId] = status;
            _subscribers[jobId] = new List<Action<string>>();
        }

        public void UpdateJob(string jobId, string status)
        {
            if (_printJobs.ContainsKey(jobId))
            {
                _printJobs[jobId] = status;

                // Notify all subscribed clients
                if (_subscribers.TryGetValue(jobId, out var clients))
                {
                    foreach (var notifyClient in clients)
                    {
                        notifyClient(status);
                    }
                }
            }
        }

        public string GetJobStatus(string jobId)
        {
            return _printJobs.TryGetValue(jobId, out var status) ? status : "Job Not Found";
        }

        public void SubscribeToJob(string jobId, Action<string> onUpdate)
        {
            if (!_subscribers.ContainsKey(jobId))
            {
                _subscribers[jobId] = new List<Action<string>>();
            }
            _subscribers[jobId].Add(onUpdate);
        }
    }
}