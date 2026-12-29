namespace VeterinerTakip.Api.Dtos
{
    public class MuayeneKaydiDto
    {
        public int Id { get; set; }
        public string HayvanAdi { get; set; } = "";
        public string Tur { get; set; } = "";
        public string Durum { get; set; } = "";
        public int UserId { get; set; }
        public List<MusahedeNotuDto> Notlar { get; set; } = [];
    }
}