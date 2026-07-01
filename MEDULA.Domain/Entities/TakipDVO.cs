using System.ComponentModel.DataAnnotations;

namespace MEDULA.Domain.Entities;

public class TakipDVO
{
    [StringLength(4)]
    public required string SonucKodu { get; set; }

    public required string SonucMesaji { get; set; }

    public required string TakipNo { get; set; }
    public required string IlkTakipNo { get; set; }

    [StringLength(10)]
    [RegularExpression(@"^\d{2}\.\d{2}\.\d{4}$", ErrorMessage = "Takip tarihi dd.MM.yyyy formatında olmalıdır.")]
    public required string TakipTarihi { get; set; }

    [StringLength(10)]
    [RegularExpression(@"^\d{2}\.\d{2}\.\d{4}$", ErrorMessage = "Kayıt tarihi dd.MM.yyyy formatında olmalıdır.")]
    public required string KayitTarihi { get; set; }

    public required int TesisKodu { get; set; }

    [StringLength(4)]
    public required string BransKodu { get; set; }

    [StringLength(11)]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "Donör T.C. Kimlik No 11 haneli olmalıdır.")]
    public required string DonorTCKimlikNo { get; set; }

    public required string HastaBasvuruNo { get; set; }

    [StringLength(1)]
    public required string TakipTipi { get; set; }

    [StringLength(1)]
    public required string TedaviTuru { get; set; }

    [StringLength(1)]
    public required string TakipDurumu { get; set; }

    [StringLength(1)]
    public required string ProvizyonTipi { get; set; }

    public required HastaBilgileriDVO HastaBilgileri { get; set; }

    [Range(0, 21)]
    public int TedaviTipi { get; set; }

    public required string FaturaTeslimNo { get; set; }

    [StringLength(1)]
    public required string SevkDurumu { get; set; }

    [RegularExpression(@"^\d{2}\.\d{2}\.\d{4}$")]
    public required string YeniDoganDogumTarihi { get; set; }

    public required string YeniDoganCocukSiraNo { get; set; }

    [StringLength(1)]
    public required string IstisnaiHal { get; set; }

    public  int FaturaIptalHakki { get; set; }

    [StringLength(10)]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "Telefon numarası 10 haneli olmalıdır.")]
    public required string HastaTelefon { get; set; }

    public required string HastaAdres { get; set; }

    public required string KurumSevkTalepNo { get; set; }

    [RegularExpression(@"^\d{2}\.\d{2}\.\d{4}$", ErrorMessage = "Maluliyet sevk tarihi dd.MM.yyyy formatında olmalıdır.")]
    public required string MaluliyetSevkTarihi { get; set; }

    public required int[] EkdsYontemGerekce { get; set; }

}

