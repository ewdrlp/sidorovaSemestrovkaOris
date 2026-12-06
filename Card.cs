namespace DarkTalesWebServer.Models
{
    public class Card
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CardType { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public int Points { get; set; }
    }
}