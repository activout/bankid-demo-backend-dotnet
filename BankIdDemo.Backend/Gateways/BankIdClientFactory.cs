using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using Refit;

namespace BankIdDemo.Backend.Gateways;

public class BankIdClientFactory(HttpClient httpClient, IOptions<BankIdSettings> bankIdSettings)
{
    public IBankIdClient Create()
    {
        httpClient.BaseAddress = new Uri(bankIdSettings.Value.ApiUrl);
        return RestService.ForGenerated<IBankIdClient>(httpClient, BankIdJsonContext.Default);
    }
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(ApiAuthRequest))]
[JsonSerializable(typeof(ApiOrderRefRequest))]
[JsonSerializable(typeof(ApiAuthResponse))]
[JsonSerializable(typeof(ApiCollectResponse))]
internal partial class BankIdJsonContext : JsonSerializerContext;
