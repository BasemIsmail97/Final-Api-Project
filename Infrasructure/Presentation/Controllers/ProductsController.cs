using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Presentation.Attributes;
using Services.Abstraction.Contracts;
using Shared;
using Shared.Dtos.ProductModule;
using Shared.Enums;
using Shared.ErrorModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
  

    public class ProductsController(IServiceManger _serviceManger) : ApiController
    {
        [RedisCache]
        [HttpGet]
        public async Task<ActionResult<PagenatedResult<ProductResultDto>> >GetAllProducts([FromQuery]ProductSpecificationParameters parameters)
       => Ok(await _serviceManger.ProductService.GetAllProductsAsync(parameters));
        [HttpGet("Brands")]
        public async Task<ActionResult<IEnumerable<BrandResultDto>>> GetAllBrands()
        => Ok( await _serviceManger.ProductService.GetAllBrandsAsync());
        [HttpGet("Types")]
        public async Task<ActionResult<IEnumerable<TypeResultDto>>> GetAllTypes()
          => Ok( await _serviceManger.ProductService.GetAllTypesAsync());
        [ProducesResponseType(typeof(ProductResultDto) ,StatusCodes.Status200OK)]

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductResultDto?>> GetProductById(int id)
        {
            var product = await _serviceManger.ProductService.GetProductByIdAsync(id);
            if (product is null)
                return NotFound();
            return Ok(product);
        }
    }
}
