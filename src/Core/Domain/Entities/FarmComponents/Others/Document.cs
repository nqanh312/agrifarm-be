using SharedDomain.Entities.Base;
using System.ComponentModel.DataAnnotations;

namespace SharedDomain.Entities.FarmComponents.Others
{
    public class Document : BaseEntity
    {
        public Guid SiteId { get; set; }
        public Site Site { get; set; }
        [MaxLength(500)]
        public string Title { get; set; }
        [MaxLength(int.MaxValue)]
        public string Description { get; set; }
        [MaxLength(int.MaxValue)]

        public string Resource { get; set; }


        public ICollection<ComponentDocument> Components { get; set; }

    }
}
