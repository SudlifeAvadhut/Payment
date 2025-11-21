using System.ComponentModel.DataAnnotations;

namespace Payment.Api.Database.DbModels
{
    public class DailyReference
    {
        [Key]
        public DateTime RefDate { get; set; }
        public int LastSeq { get; set; }
    }
}
