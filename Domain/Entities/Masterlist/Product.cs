using Domain.Entities.Inheritance;

namespace Domain.Entities.Masterlist
{
    public class Product : BaseEntity
    {
        public required string Name { get; set; }
    }
}
