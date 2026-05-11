using Newtonsoft.Json;
using SharedDomain.Entities.Training;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SharedDomain.Entities.Schedules.Additions
{
    public class TrainingDetail : AdditionOfActivity
    {
        public Guid ExpertId { get; set; }
        public ExpertInfo Expert { get; set; }

        public string? Title { get; set; }
        [MaxLength(int.MaxValue)]
        public string? Description { get; set; }
        private string _contents;
        [MaxLength(int.MaxValue)]
        public string? Content
        {
            get => _contents;
            private set
            {
                _contents = value;

            }
        }

        [NotMapped]
        public List<string> Contents
        {
            get => !string.IsNullOrWhiteSpace(_contents) ?
                JsonConvert.DeserializeObject<List<string>>(_contents)!
                : new();
            set => _contents = JsonConvert.SerializeObject(value);
        }
    }
}
