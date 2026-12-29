namespace VeterinerTakip.Api.Entities
{
    public class MusahedeNotu
    {
        public int Id { get; set; }
        public string Metin { get; set; } = "";
        public DateTime Tarih { get; set; } = DateTime.UtcNow;
        public int MuayeneKaydiId { get; set; }
        public MuayeneKaydi? MuayeneKaydi { get; set; }
    }
}
