namespace MEDULA.Domain.Entities;

public class TakipOkuGirisDVO
{
    
    public required int SaglikTesisKodu { get; set; }

    public required string TakipNo { get; set; }

    public int? YeniTedaviTipi { get; set; }

    public required string KtsHbysKodu { get; set; }
}
