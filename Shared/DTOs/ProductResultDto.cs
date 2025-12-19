namespace Shared.DTOs
{
    public record ProductResultDto
    {
        // things related to end User
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string PictureUrl { get; set; }
        public decimal Price { get; set; }

        // FK
        public string BrandName { get; set; }

        // FK
        public string TypeName { get; set; }
    }
}
