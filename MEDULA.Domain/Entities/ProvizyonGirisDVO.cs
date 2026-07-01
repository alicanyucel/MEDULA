using System.ComponentModel.DataAnnotations;

public class ProvizyonGirisDVO
{
    [Required]
    public int AglikTesisKodu { get; set; }

    [StringLength(11, MinimumLength = 11)]
    public string? HastaTCKimlikNo { get; set; }

    [StringLength(1, MinimumLength = 1)]
    public string? SigortaliTuru { get; set; }

    [StringLength(4, MinimumLength = 1)]
    public required string BransKodu { get; set; }

    [StringLength(1, MinimumLength = 1)]
    public string? DevredilenKurum { get; set; }

    [StringLength(10, MinimumLength = 10)]
    [RegularExpression(@"^\d{2}\.\d{2}\.\d{4}$", ErrorMessage = "Tarih formatı dd.MM.yyyy olmalıdır.")]
    public required string ProvizyonTarihi { get; set; }

    [StringLength(1, MinimumLength = 1)]
    public required string ProvizyonTipi { get; set; }

    [StringLength(1, MinimumLength = 1)]
    public required string TakipTipi { get; set; }

    public string? TakipNo { get; set; }

    public string? IstisnaiHal { get; set; }
    [StringLength(10, MinimumLength = 10)]
    [RegularExpression(@"^\d{2}\.\d{2}\.\d{4}$", ErrorMessage = "Tarih formatı dd.MM.yyyy olmalıdır.")]
    public string? YatisBitisTarihi { get; set; }

    [StringLength(1, MinimumLength = 1)]
    public required string TedaviTuru { get; set; }

    [StringLength(1, MinimumLength = 1)]
    public required string TedaviTipi { get; set; }
    [StringLength(11, MinimumLength = 11)]
    public string? DonorTCKimlikNo { get; set; }

    public string? YakinlikKodu { get; set; }
    public string? PlakaNo { get; set; }
    public int? YesilKartSevkEdenTesisKodu { get; set; }

    [StringLength(10, MinimumLength = 10)]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "Telefon numarası 10 haneli olmalıdır.")]
    public string? HastaTelefon { get; set; }

    [StringLength(100)]
    public string? HastaAdres { get; set; }

    [StringLength(10, MinimumLength = 10)]
    [RegularExpression(@"^\d{2}\.\d{2}\.\d{4}$", ErrorMessage = "Tarih formatı dd.MM.yyyy olmalıdır.")]
    public string? VakaTarihi { get; set; }

    public required string KtsHbysKodu { get; set; }

    public required string KurumSevkTalepNo { get; set; }


    [StringLength(10, MinimumLength = 10)]
    [RegularExpression(@"^\d{2}\.\d{2}\.\d{4}$", ErrorMessage = "Tarih formatı dd.MM.yyyy olmalıdır.")]

    public string? MaluliyetSevkTarihi { get; set; } 

    public int? VakaIl { get; set; }
    public int? VakaIlce { get; set; }

    public int[]? EkdsYontemGerekce { get; set; }


}