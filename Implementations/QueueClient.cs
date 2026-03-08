using MessageQueue.Data;
using MessageQueue.Interfaces;
using MessageQueue.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MessageQueue.Implementations
{
    public class QueueClient:IQueueClient
    {
        private readonly QueueDbContext _queueDbContext;
        public QueueClient(QueueDbContext queueDbContext) {
        
        _queueDbContext= queueDbContext;
        }

        public async Task<int> SendData(ApiRequestQueue Request)
        {
           _queueDbContext.ApiRequestQueues.Add(Request);
            return await _queueDbContext.SaveChangesAsync();
        }

        public async Task<List<ApiRequestQueue>> GetApiRequestQueue()
        {
            return await _queueDbContext.ApiRequestQueues.Where(request => request.Status == 0).OrderBy(r => r.CreatedAt).ToListAsync();
        }
    }
}
