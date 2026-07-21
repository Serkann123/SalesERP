using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SalesERP.UI.ViewModels.Common;
using System.Net;

namespace SalesERP.UI.Extensions;

public static class ModelStateExtensions
{
    public static async Task AddApiErrorsToModelStateAsync(
        this Controller controller,
        HttpResponseMessage responseMessage)
    {
        var body =
            await responseMessage.Content
                .ReadAsStringAsync();

        if (string.IsNullOrWhiteSpace(body))
        {
            controller.ModelState.AddModelError(
                string.Empty,
                $"İşlem başarısız: " +
                $"{(int)responseMessage.StatusCode} " +
                $"{responseMessage.ReasonPhrase}");

            return;
        }

        if (TryAddValidationErrors(
                controller,
                body))
        {
            return;
        }

        var problemMessage =
            TryGetProblemMessage(body);

        if (!string.IsNullOrWhiteSpace(
                problemMessage))
        {
            controller.ModelState.AddModelError(
                string.Empty,
                problemMessage);

            return;
        }

        if (IsPlainText(body))
        {
            controller.ModelState.AddModelError(
                string.Empty,
                CleanApiMessage(body));

            return;
        }

        controller.ModelState.AddModelError(
            string.Empty,
            $"İşlem başarısız: " +
            $"{(int)responseMessage.StatusCode} " +
            $"{responseMessage.ReasonPhrase}");
    }

    private static bool TryAddValidationErrors(
        Controller controller,
        string body)
    {
        try
        {
            var errorResponse =
                JsonConvert.DeserializeObject<
                    ApiValidationErrorResponse>(
                        body);

            if (errorResponse?.Errors is null ||
                errorResponse.Errors.Count == 0)
            {
                return false;
            }

            var errorAdded = false;

            foreach (var error in
                     errorResponse.Errors)
            {
                if (error.Value is null)
                    continue;

                foreach (var message in
                         error.Value)
                {
                    if (string.IsNullOrWhiteSpace(
                            message))
                    {
                        continue;
                    }

                    controller.ModelState
                        .AddModelError(
                            error.Key,
                            message);

                    errorAdded = true;
                }
            }

            return errorAdded;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static string?
        TryGetProblemMessage(string body)
    {
        try
        {
            var json = JObject.Parse(body);

            return json["message"]?.ToString()
                   ?? json["detail"]?.ToString()
                   ?? json["title"]?.ToString();
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static bool IsPlainText(
        string body)
    {
        var trimmed = body.Trim();

        return !trimmed.StartsWith('{') &&
               !trimmed.StartsWith('[');
    }

    private static string CleanApiMessage(string body)
    {
        return body.Trim().Trim('"');
    }
}