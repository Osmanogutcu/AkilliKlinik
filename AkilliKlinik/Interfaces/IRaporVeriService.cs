using AkilliKlinik.Reports;

namespace AkilliKlinik.Interfaces;

public interface IRaporVeriService
{
    ReceteRaporDto? ReceteDetayRaporuGetir(int receteId);
    ReceteRaporDto? ReceteKoduIleRaporGetir(string receteKodu);
    List<BransRandevuIstatistikDto> BransBazliRandevuSayilariGetir(DateTime? baslangic = null, DateTime? bitis = null);
    List<EnSikIlacDto> EnSikYazilanIlaclariGetir(int adet = 10);
}

