using System.ComponentModel.DataAnnotations;

namespace MEDULA.Domain.Entities;

public class SigortaliGecmisDVO
{
    [StringLength(11, MinimumLength = 11)]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "T.C. Kimlik No 11 haneli olmalıdır.")]
    public required string TckNo { get; set; }

    [StringLength(1)]
    public required string ProvTipi { get; set; }

    [StringLength(10)]
    [RegularExpression(@"^\d{2}\.\d{2}\.\d{4}$", ErrorMessage = "Provizyon tarihi dd.MM.yyyy formatında olmalıdır.")]
    public required string ProvTarihi { get; set; }

    [StringLength(10)]
    [RegularExpression(@"^\d{2}\.\d{2}\.\d{4}$", ErrorMessage = "Vaka tarihi dd.MM.yyyy formatında olmalıdır.")]
    public required string VakaTarihi { get; set; }

    [StringLength(20)]
    public string? PlakaNo { get; set; }

    public required string VakaIl { get; set; }

    public required string VakaIlce { get; set; }
}
