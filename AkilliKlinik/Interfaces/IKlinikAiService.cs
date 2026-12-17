using AkilliKlinik.Entities;

namespace AkilliKlinik.Interfaces;

public interface IKlinikAiService
{
    Task<string> PoliklinikVeOnTaniOnerAsync(string sikayet, DateTime dogumTarihi, string kronikHastaliklar);
    Task<string> IlacAlerjiVeEtkilesimAnaliziAsync(Hasta hasta, List<Ilac> secilenIlaclar);
    Task<string> HastaGecmisiOzetleAsync(Hasta hasta, List<Muayene> gecmisMuayeneler);
    Task<string> HastaBilgilendirmeNotuUretAsync(Hasta hasta, List<Ilac> secilenIlaclar, string teshis);
    Task<string> DogalDilFiltreIsteAsync(string kullaniciCumlesi);
}

