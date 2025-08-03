using DemogRPC.API.Protos;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace DemogRPC.API.Services
{
    public class ProductServiceRepository : ProductProtoService.ProductProtoServiceBase
    {
        private readonly static List<Product> ListesProduits = [];

        public override Task<Product> GetProductRepositoryById(GetProductRequest request, ServerCallContext context)
        {
            var product = ListesProduits.FirstOrDefault(p => p.Id == request.Id);
            if (product == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, "Product not found"));
            }
            return Task.FromResult(product);
        }

        public override Task<ProductListResponse> ListProductsRepository(Empty request, ServerCallContext context)
        {
            var response = new ProductListResponse();
            response.Products.AddRange(ListesProduits);

            if (response.Products.Count == 0)
            {
                throw new RpcException(new Status(StatusCode.NotFound, "No products found"));
            }

            return Task.FromResult(response);
        }

        public override Task<Product> CreateProductRepository(CreateProductRequest request, ServerCallContext context)
        {
            var newProduct = new Product
            {
                Id = ListesProduits.Any() ? ListesProduits.Max(p => p.Id) + 1 : 1,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price
            };

            ListesProduits.Add(newProduct);

            return Task.FromResult(newProduct);
        }

        public override Task<Product> UpdateProductRepository(UpdateProductRequest request, ServerCallContext context)
        {
            var product = ListesProduits.FirstOrDefault(p => p.Id == request.Id);

            if (product == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, "Produit introuvable"));
            }

            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;

            return Task.FromResult(product);
        }
        public override Task<Empty> DeleteProductRepository(DeleteProductRequest request, ServerCallContext context)
        {
            var product = ListesProduits.FirstOrDefault(p => p.Id == request.Id);

            if (product == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, "Produit introuvable"));
            }

            ListesProduits.Remove(product);

            return Task.FromResult(new Empty());
        }




    }
}
