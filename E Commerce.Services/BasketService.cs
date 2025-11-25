using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.BaskctModule;
using E_Commerce.Services.Exceptions;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.DTOs.BasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;
        public BasketService(IBasketRepository basketRepository,IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }
        public async Task<BasketDTO> CreateOrUpdateBasketAsync(BasketDTO basket)
        {
            var CustomerBasket= _mapper.Map<CustomerBasket>(basket);
            var CreateOrUpdateBasket = await _basketRepository.CreateOrUpdateBasketAsync(CustomerBasket);
            return _mapper.Map<BasketDTO>(CreateOrUpdateBasket);
        }

        public async Task<bool> DeleteBasketAsync(string BasketId) => await _basketRepository.DeleteBasketAsync(BasketId);

        public async Task<BasketDTO> GetBasketAsync(string BasketId)
        {
           var Basket = await _basketRepository.GetBasketAsync(BasketId);
            if (Basket == null)
                throw new BasketNotFoundException(BasketId);
            return _mapper.Map<BasketDTO>(Basket);
        }
    }
}
