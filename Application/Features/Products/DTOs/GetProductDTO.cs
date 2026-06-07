namespace Application.Features.Products.DTOs
{
    public class GetProductDTO
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
    }
}
