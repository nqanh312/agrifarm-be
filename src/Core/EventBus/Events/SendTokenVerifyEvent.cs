using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBus.Events
{
    public class SendTokenVerifyEvent
    {
        public string ToEmail { get; set; }
        public string Token { get; set; }
    }
}
