using MessageQueue.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MessageQueue.Interfaces
{
    public  interface IQueueClient
    {
        public  Task<int> SendData(ApiRequestQueue Request);

        public Task<List<ApiRequestQueue>> GetApiRequestQueue();
    }
}
