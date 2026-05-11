using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBus.Events
{
    public class WelcomeEvent
    {
        public string ToEmail { get; set; }
        public string FullName { get; set; }
        public string SiteName { get; set; }
        public string Password { get; set; }
    }
}
