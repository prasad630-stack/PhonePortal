using System.ComponentModel.DataAnnotations;

namespace DeviceHubLite.Models
{
    public class InsuranceProvider
    {
        public int Id { get; set; }
        [Required, StringLength(80)] public string Name { get; set; } = string.Empty;
    }
}
