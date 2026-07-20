using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Shared.Utilities;
using SalesERP.UI.Dtos.UserDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModels.Common;
using System.Net;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Business;

public class UserService : BaseService, IUserService
{
    private const string Endpoint = "Users";

    public UserService(IHttpClientFactory httpClientFactory)
        : base(httpClientFactory)
    {
    }

    public Task<IPagedList<ResultUserDto>> GetAllAsync(
        GridifyRequest request)
    {
        return GetPagedListAsync<ResultUserDto>(
            Endpoint,
            request);
    }

    public async Task<List<ResultUserDto>> GetAllAsync()
    {
        var request = new GridifyRequest
        {
            Page = 1,
            PageSize = 100,
            OrderBy = "UserName"
        };

        var result =
            await GetPagedListAsync<ResultUserDto>(
                Endpoint,
                request);

        return result.ToList();
    }

    public async Task<UpdateUserDto?> GetByIdAsync(int id)
    {
        if (id <= 0)
            return null;

        var response = await _httpClient.GetAsync(
            $"{Endpoint}/{id}");

        if (response.StatusCode ==
            HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<UpdateUserDto>();
    }

    public async Task<IdentityResult> CreateAsync(
        CreateUserDto dto)
    {
        var request = new
        {
            dto.Name,
            dto.Surname,
            dto.UserName,
            dto.Password,
            PhoneNumber = PhoneNumberUtility.Normalize(dto.PhoneNumber),
            dto.ImageUrl,
            dto.Email,
            dto.RoleName
        };

        var response =
            await _httpClient.PostAsJsonAsync(
                Endpoint,
                request);

        return await ToIdentityResultAsync(response);
    }

    public async Task<IdentityResult> UpdateAsync(
        UpdateUserDto dto)
    {
        var request = new
        {
            dto.Id,
            dto.Name,
            dto.Surname,
            dto.UserName,
            dto.Password,
            PhoneNumber = PhoneNumberUtility.Normalize(dto.PhoneNumber),
            dto.ImageUrl,
            dto.Email,
            dto.RoleName,
            dto.Status
        };

        var response =
            await _httpClient.PutAsJsonAsync(
                $"{Endpoint}/{dto.Id}",
                request);

        return await ToIdentityResultAsync(response);
    }

    public async Task<IdentityResult> DeleteAsync(int id)
    {
        var response =
            await _httpClient.DeleteAsync(
                $"{Endpoint}/{id}");

        return await ToIdentityResultAsync(response);
    }

    private static async Task<IdentityResult>
        ToIdentityResultAsync(
            HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return IdentityResult.Success;

        if (response.StatusCode ==
            HttpStatusCode.BadRequest)
        {
            try
            {
                var problem = await response.Content
                    .ReadFromJsonAsync<
                        ValidationProblemDetails>();

                if (problem?.Errors is not null)
                {
                    var errors = problem.Errors
                        .SelectMany(error =>
                            error.Value.Select(message =>
                                new IdentityError
                                {
                                    Code = error.Key,
                                    Description = message
                                }))
                        .ToArray();

                    if (errors.Length > 0)
                        return IdentityResult.Failed(
                            errors);
                }
            }
            catch
            {
                // Yanýt ValidationProblemDetails deðilse
                // aþaðýdaki genel hata kullanýlýr.
            }
        }

        var content = await response.Content
            .ReadAsStringAsync();

        var message = response.StatusCode switch
        {
            HttpStatusCode.NotFound =>
                "Kullanýcý bulunamadý.",

            HttpStatusCode.Conflict =>
                CleanMessage(
                    content,
                    "Bu iþlem gerçekleþtirilemedi."),

            HttpStatusCode.Forbidden =>
                "Bu iþlem için yetkiniz bulunmuyor.",

            HttpStatusCode.Unauthorized =>
                "Oturumunuz sona ermiþ olabilir.",

            _ =>
                CleanMessage(
                    content,
                    "Kullanýcý iþlemi sýrasýnda bir hata oluþtu.")
        };

        return IdentityResult.Failed(
            new IdentityError
            {
                Code = response.StatusCode.ToString(),
                Description = message
            });
    }

    private static string CleanMessage(
        string? content,
        string defaultMessage)
    {
        if (string.IsNullOrWhiteSpace(content))
            return defaultMessage;

        return content
            .Trim()
            .Trim('"');
    }
}