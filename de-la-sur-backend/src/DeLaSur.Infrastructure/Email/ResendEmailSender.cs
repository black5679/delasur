using System.Net.Http.Json;
using DeLaSur.Application.Abstractions.Email;
using Microsoft.Extensions.Configuration;

namespace DeLaSur.Infrastructure.Email;

internal sealed class ResendEmailSender(IHttpClientFactory httpClientFactory, IConfiguration configuration) : IEmailSender
{
    public async Task SendAsync(string recipient, string subject, string html, CancellationToken cancellationToken)
    {
        string apiKey = configuration["Email:ResendApiKey"] ?? string.Empty;
        string from = configuration["Email:From"] ?? string.Empty;
        if (string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(from))
        {
            throw new InvalidOperationException("El correo transaccional no está configurado.");
        }

        using HttpRequestMessage request = new(HttpMethod.Post, "https://api.resend.com/emails")
        {
            Content = JsonContent.Create(new { from, to = new[] { recipient }, subject, html })
        };
        request.Headers.Authorization = new("Bearer", apiKey);
        HttpResponseMessage response = await httpClientFactory.CreateClient("Resend").SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
