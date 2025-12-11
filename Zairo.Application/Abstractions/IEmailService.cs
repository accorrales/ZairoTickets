using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.Abstractions;
public interface IEmailService
{
    Task SendAsync(string to, string subject, string htmlBody, byte[]? inlineQr = null, CancellationToken ct = default);
}

