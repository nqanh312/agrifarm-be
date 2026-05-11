using EventBus.Defaults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBus.Events
{
    public class NotifyEvent
    {
        public string? ReferenceTo { get; set; } = null;
        public string Content { get; set; }
        public NotifyType Type { get; set; }
        public List<string> TargetIds { get; set; } = new ();
        public DateTime CreatedDate { get; set; }
    }
}
