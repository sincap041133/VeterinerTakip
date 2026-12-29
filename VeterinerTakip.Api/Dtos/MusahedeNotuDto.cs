namespace VeterinerTakip.Api.Dtos
{
    public class MusahedeNotuDto
    {
        public int Id { get; set; }
        public string Metin { get; set; } = "";
        public DateTime Tarih { get; set; }
        public int MuayeneKaydiId { get; set; }
    }
}