using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Dtos.RoleDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Comon;
using System.Net;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Business;

public class RolesService : BaseService, IRoleService
{
    private const string Endpoint = "Roles";

    public RolesService(
        IHttpClientFactory httpClientFactory)
        : base(httpClientFactory)
    {
    }

    public Task<IPagedList<ResultRoleDto>> GetAllAsync(GridifyRequest request)
    {
        return GetPagedListAsync<ResultRoleDto>(
            Endpoint,
            request);
    }

    public async Task<List<ResultRoleDto>> GetAllAsync()
    {
        var request = new GridifyRequest
        {
            Page = 1,
            PageSize = 100,
            OrderBy = "Name"
        };

        var result =
            await GetPagedListAsync<ResultRoleDto>(
                Endpoint,
                request);

        return result.ToList();
    }

    public async Task<UpdateRoleDto?> GetByIdAsync(int id)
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
            .ReadFromJsonAsync<UpdateRoleDto>();
    }

    public async Task<IdentityResult> CreateAsync(CreateRoleDto dto)
    {
        var request = new
        {
            dto.Name,
            dto.Description
        };

        var response =
            await _httpClient.PostAsJsonAsync(
                Endpoint,
                request);

        return await ToIdentityResultAsync(response);
    }

    public async Task<IdentityResult> UpdateAsync(UpdateRoleDto dto)
    {
        var request = new
        {
            dto.Id,
            dto.Name,
            dto.Description,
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
        ToIdentityResultAsync(HttpResponseMessage response)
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
                    {
                        return IdentityResult.Failed(
                            errors);
                    }
                }
            }
            catch
            {
                // Genel hata aþaðýda oluþturulur.
            }
        }

        var content = await response.Content.ReadAsStringAsync();

        var message = response.StatusCode switch
        {
            HttpStatusCode.NotFound =>
                "Rol bulunamadý.",

            HttpStatusCode.Conflict =>
                CleanMessage(
                    content,
                    "Rol iþlemi gerçekleþtirilemedi."),

            HttpStatusCode.Forbidden =>
                "Bu iþlem için yetkiniz bulunmuyor.",

            HttpStatusCode.Unauthorized =>
                "Oturumunuz sona ermiþ olabilir.",

            _ =>
                CleanMessage(
                    content,
                    "Rol iþlemi sýrasýnda bir hata oluþtu.")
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

        return content.Trim().Trim('"');
    }
}