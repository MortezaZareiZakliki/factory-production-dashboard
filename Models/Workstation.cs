using FactoryDashboard.Resources;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FactoryDashboard.Models
{
    public class Workstation
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Required")]
        [StringLength(50, ErrorMessage = "StringLength")]

        public string Code { get; set; } = string.Empty;

        [Range(0, 10000, ErrorMessage = "Range")]
        public int HourlyCapacity { get; set; }

        public WorkstationStatus Status { get; set; } = WorkstationStatus.Active;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<WorkstationTranslation> Translations { get; set; } = new List<WorkstationTranslation>();

        [NotMapped]
        public string Name
        {
            get
            {
                var currentLang = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName; // "fa", "en"
                var translation = Translations?.FirstOrDefault(t => t.LanguageCode == currentLang);

                // اگر ترجمه برای زبان فعلی نبود، انگلیسی را برگردان
                return translation?.Name
                    ?? Translations?.FirstOrDefault(t => t.LanguageCode == "en")?.Name
                    ?? Code;
            }
        }
    }

    public enum WorkstationStatus
    {
        Active = 1,
        Maintenance = 2,
        Offline = 3
    }
}
