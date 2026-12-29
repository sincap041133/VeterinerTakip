namespace VeterinerTakip.Api.Entities
{
    public class MuayeneKaydi
    {
        public int Id { get; set; }
        public string HayvanAdi { get; set; } = "";
        public string Tur { get; set; } = "";
        public string Durum { get; set; } = "Acik";
        public int UserId { get; set; }
        public User? User { get; set; }
        public List<MusahedeNotu> Notlar { get; set; } = new();
    }
}
