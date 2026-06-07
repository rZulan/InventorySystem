using Application.Common.Results;
using Application.Features.Products.DTOs;
using Application.Interfaces;
using Domain.Entities.Masterlist;
using MediatR;

namespace Application.Features.Products.Commands
{
    public record CreateProductCommand(CreateProductDTO CreateProductDTO) : IRequest<Result<object>>;
    public class CreateProductCommandHandler(IProductRepository repository) : IRequestHandler<CreateProductCommand, Result<object>>
    {
        private readonly IProductRepository _repository = repository;

        public async Task<Result<object>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = new Product
            {
                Name = request.CreateProductDTO.Name
            };

            await _repository.AddAsync(product);
            await _repository.SaveChangesAsync();

            return Result<object>.Success(null);
        }
    }
}
