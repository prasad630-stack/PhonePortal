using System.ComponentModel.DataAnnotations;
using DeviceHubLite.Validation;

namespace DeviceHubLite.Models
{
    public class Device
    {
        public int Id { get; set; }
        [Required] public int BrandId { get; set; }
        [Required] public int InsuranceProviderId { get; set; }
        [Required, StringLength(120)] public string ModelName { get; set; } = string.Empty;
        [Required, Imei] [Display(Name = "IMEI (15 digits)")] public string Imei { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Brand? Brand { get; set; }
        public InsuranceProvider? InsuranceProvider { get; set; }
    }
}
