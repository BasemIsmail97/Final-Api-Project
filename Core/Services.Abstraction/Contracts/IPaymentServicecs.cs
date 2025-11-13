using Shared.Dtos.BasketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstraction.Contracts
{
    public interface IPaymentServicecs
    {
        Task<BasketDto> CreateOrUpdatePaymentIntentAsync(string basketid);
        Task UpdatePyamentStatusAsync(string json ,string signtaureheadr);
    }
}
