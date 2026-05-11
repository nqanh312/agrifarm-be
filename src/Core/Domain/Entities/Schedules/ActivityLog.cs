using SharedDomain.Entities.Base;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedDomain.Entities.Schedules
{
    public class ActivityLog: BaseEntity
    {
        public Guid ActivityId { get; set; }
        public Activity Activity { get; set; }
        [MaxLength(int.MaxValue)]
        public string Content {  get; set; }
        public Guid? ActorId { get; set; }
        public MinimalUserInfo Actor {  get; set; }
        public bool IsWarning { get; set; }

        [MaxLength(int.MaxValue)]
        public string Reference {  get; set; }  
    }
}
