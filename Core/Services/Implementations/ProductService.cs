using AutoMapper;
using Domain.Contracts;
using Domain.Entities.ProductModule;
using Domain.Exceptions;
using Domain.Exceptions.notFoundExceptions;
using Services.Abstraction.Contracts;
using Services.Specifications;
using Shared;
using Shared.Dtos.ProductModule;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementations
{
    public class ProductService(IUnitOfWorkcs unitOfWorkcs ,IMapper mapper) : IProductService
    {
        private readonly IUnitOfWorkcs _unitOfWorkcs = unitOfWorkcs;
        private readonly IMapper _mapper = mapper;


        
        public async Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync()
        {
            var brands =await _unitOfWorkcs.GetRepository<ProductBrand, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<BrandResultDto>>(brands);

        }

        public async Task<PagenatedResult<ProductResultDto>> GetAllProductsAsync(ProductSpecificationParameters parameters)
        {
            var rebo = _unitOfWorkcs.GetRepository<Product, int>();
            var spec = new ProductWithBrandAndTypeSpecification(parameters);
            var products = await rebo.GetAllAsync(spec);
            var ProductResult= _mapper.Map<IEnumerable<ProductResultDto>>(products);
            var pageSize = ProductResult.Count();
            var CountSpecification = new ProductCountSpecification(parameters);
            var TotalCount = await rebo.CountAsync(CountSpecification);

            return new PagenatedResult<ProductResultDto>(parameters.PageIndex, pageSize, TotalCount, ProductResult);
        }

        public async Task<IEnumerable<TypeResultDto>> GetAllTypesAsync()
        {
           var types = await _unitOfWorkcs.GetRepository<ProductType, int>().GetAllAsync(); 
              return  _mapper.Map<IEnumerable<TypeResultDto>>(types);
        }

        public async Task<ProductResultDto?> GetProductByIdAsync(int id)
        {
            var spec = new ProductWithBrandAndTypeSpecification(id);
            var product = await  _unitOfWorkcs.GetRepository<Product, int>().GetByIdAsync(spec);
            if (product is null)
            {
                throw new ProductNotFoundException(id);
            }
            return  _mapper.Map<ProductResultDto?>(product);
        }
    }
}
