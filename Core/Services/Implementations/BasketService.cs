using AutoMapper;
using Domain.Contracts;
using Domain.Entities.BasketModule;
using Domain.Exceptions;
using Domain.Exceptions.notFoundExceptions;
using Services.Abstraction.Contracts;
using Shared.Dtos.BasketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementations
{
    public class BasketService(IBasketRepository basketRepository,IMapper mapper) : IBasketService
    {
        private readonly IBasketRepository _basketRepository = basketRepository;
        private readonly IMapper _mapper = mapper;

        public async Task<BasketDto?> CreateOrUpdateBasketAsync(BasketDto basketDto)
        {
            var Basket = _mapper.Map<CustomerBasket> (basketDto);
            var CreatedOrUpdatedBasket = await _basketRepository.CreateOrUpdateBasketAsync(Basket);
            return CreatedOrUpdatedBasket is null ? throw new Exception("Can Not Create or Update Basket")
                : _mapper.Map<BasketDto> (CreatedOrUpdatedBasket);
            
        }

        public async Task<bool> DeleteBasketAsync(string id)
       => await _basketRepository .DeleteBasketAsync(id);

        public async Task<BasketDto> GetBasketAsync(string id)
        {
            var Basket = await _basketRepository.GetBasketAsync(id);
            
            return Basket is null ? throw new BasketNotFoundException(id) :_mapper.Map<BasketDto>(Basket);
        }
    }
}
