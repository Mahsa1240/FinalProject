

namespace ApplicationService.Dtos.ProductDtos
{
    public class DeleteProductDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int UnitPrice { get; set; }
        public int Quantity { get; set; }

        public int Price { get { return UnitPrice * Quantity; } }


    }
}
