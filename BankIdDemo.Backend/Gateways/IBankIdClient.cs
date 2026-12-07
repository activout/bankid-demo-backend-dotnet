using Refit;

namespace BankIdDemo.Backend.Gateways;

// https://www.bankid.com/en/utvecklare/guider/teknisk-integrationsguide/graenssnittsbeskrivning/auth

public interface IBankIdClient
{
    [Post("/auth")]
    Task<ApiAuthResponse> Auth([Body] ApiAuthRequest request);

    [Post("/sign")]
    Task<ApiAuthResponse> Sign([Body] ApiAuthRequest request);

    [Post("/collect")]
    Task<ApiCollectResponse> Collect([Body] ApiOrderRefRequest request);

    [Post("/cancel")]
    Task Cancel([Body] ApiOrderRefRequest request);
}

public record ApiCollectResponse(string OrderRef, string Status, string? HintCode, ApiCompletionData? CompletionData);

public record ApiCompletionData(
    ApiUser User,
    ApiDevice Device,
    string BankIdIssueDate,
    ApiStepUp? StepUp,
    string Signature,
    string OcspResponse);

public record ApiUser(string PersonalNumber, string Name, string GivenName, string Surname);
public record ApiDevice(string IpAddress, string Uhi);
public record ApiStepUp(bool Mrtd);

public record ApiOrderRefRequest(string OrderRef);

public record ApiAuthRequirements(bool? PinCode);

public record ApiAuthRequest(
    string EndUserIp,
    ApiAuthRequirements? Requirement = null,
    string? UserVisibleData = null,
    string? UserNonVisibleData = null,
    string? UserVisibleDataFormat = null);

public record ApiAuthResponse(
    string OrderRef,
    string AutoStartToken,
    string QrStartToken,
    string QrStartSecret);