using System.ComponentModel.DataAnnotations;

namespace MEDULA.Domain.Entities;

public class YeniDoganBilgiDVO
{

    [StringLength(10)]
    [RegularExpression(@"^\d{2}\.\d{2}\.\d{4}$", ErrorMessage = "Doğum tarihi dd.MM.yyyy formatında olmalıdır.")]
    public required string DogumTarihi { get; set; }

    public required int CocukSira { get; set; }
}
