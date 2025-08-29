
using ApplicationService.Dtos.ProductDtos;
using Model.DomainModels;
using Model.ServiceModel;

namespace ApplicationService
{
    public class ProductApplicationService
    {
        private readonly ProductServiceModel _productServiceModel;

        public ProductApplicationService()
        {
            _productServiceModel = new ProductServiceModel();
        }

        #region [-GetAll-]
        public List<GetProductDto> GetAll()
        {
            var products = _productServiceModel.SelectAll();
            var getProductDtos = new List<GetProductDto>();

            foreach (var item in products)
            {
                var gpd = new GetProductDto();

                {
                    gpd.Id = item.Id;
                    gpd.Title = item.Title;
                    gpd.UnitPrice = item.UnitPrice;
                    gpd.Quantity = item.Quantity;
                            
                }
                getProductDtos.Add(gpd);
            }
            return getProductDtos;
        }

        #endregion

        #region [-Post-]
        public void post(PostProductDto postProductDto)
        {
            var product = new Product();
            {
                product.Title = postProductDto.Title;
                product.UnitPrice = postProductDto.UnitPrice;
                product.Quantity = postProductDto.Quantity;
               
            }
            _productServiceModel.Insert(product);

        }

        #endregion

        #region [-Put-]
        public void put(PutProductDto putProductDto)
        {
            var product = _productServiceModel.SelectById(putProductDto.Id);
            if (product != null)
            {
                product.Title = putProductDto.Title;
                product.UnitPrice = putProductDto.UnitPrice;
                product.Quantity = putProductDto.Quantity;

                _productServiceModel.Update(product);
            }
        }

        #endregion

        #region [-Delete-]
        public void Delete(int id)
        {
            _productServiceModel.Delete(id);
        }

        #endregion   

    }
}
