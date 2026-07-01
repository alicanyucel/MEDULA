using System.ComponentModel.DataAnnotations;

namespace MEDULA.Domain.Entities;

public class HastaBilgileriDVO
{

    [StringLength(11, MinimumLength = 11)]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "TC Kimlik No 11 haneli rakamlardan oluşmalıdır.")]
    public required string TcKimlikNo { get; set; }

    [StringLength(50)]
    public required string Ad { get; set; }

    [StringLength(50)]
    public required string Soyad { get; set; }

    [StringLength(1, MinimumLength = 1)]
    [RegularExpression(@"^[EK]$", ErrorMessage = "Cinsiyet E (Erkek) veya K (Kadın) olmalıdır.")]
    public required string Cinsiyet { get; set; }

    [StringLength(10, MinimumLength = 10)]
    [RegularExpression(@"^\d{2}\.\d{2}\.\d{4}$", ErrorMessage = "Doğum tarihi dd.MM.yyyy formatında olmalıdır.")]
    public required string DogumTarihi { get; set; }

    [StringLength(1, MinimumLength = 1)]
    [RegularExpression(@"^[1-4]$", ErrorMessage = "Sigortalı Türü 1, 2, 3 veya 4 olmalıdır.")]
    public required string SigortaliTuru { get; set; }

    [StringLength(1, MinimumLength = 1)]
    public required string DevredilenKurum { get; set; }

    [StringLength(1)]
    public string? KatilimPayindanMuaf { get; set; }

    public string? KapsamAdi { get; set; }

    [StringLength(1)]
    public string? IlaveUcrettenMuaf { get; set; }
}
