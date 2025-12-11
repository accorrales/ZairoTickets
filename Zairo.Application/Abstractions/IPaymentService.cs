using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.Abstractions;
public interface IPaymentService
{
    Task<string> CreatePaymentIntentAsync(decimal amount, string currency, CancellationToken ct = default);
    Task<bool> ConfirmAsync(string paymentIntentId, CancellationToken ct = default);
}
