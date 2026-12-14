namespace TELE3.API
{
    public class ClientDto
    {
        public int Id { get; set; }
        public string Familiya { get; set; } = "";
        public string Imya { get; set; } = "";
        public string Otchestvo { get; set; } = "";
        public string Pasport { get; set; } = "";  
        public string Adres { get; set; } = "";    
        public string Phone { get; set; } = "";
        public string Tarif { get; set; } = "";
        public int TariffId { get; set; } = 1;     
    }
}