namespace MEDULA.Domain.Entities;

public class ProvizyonSonucDVO
{
    public required string SonucKodu { get; set; }
    public required string SonucMesaji { get; set; }
    public required string TakipNo { get; set; }
    public required HastaBilgileriDVO HastaBilgileri { get; set; }
    public required string HastaBasvuruNo { get; set; }
    public required SigortaliAdliGecmisDVO[] SigortaliAdliGecmisi { get; set; }
}
