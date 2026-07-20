using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SalesERP.UI.ViewModels.Common;
using System.Net;

namespace SalesERP.UI.Extensions
{
    public static class ModelStateExtensions
    {
        public static async Task AddApiErrorsToModelStateAsync(this Controller controller, HttpResponseMessage responseMessage)
        {
            var body = await responseMessage.Content.ReadAsStringAsync();

            if (responseMessage.StatusCode == HttpStatusCode.BadRequest)
            {
                var errorResponse = JsonConvert.DeserializeObject<ApiValidationErrorResponse>(body);

                if (errorResponse?.Errors != null)
                {
                    foreach (var error in errorResponse.Errors)
                    {
                        foreach (var message in error.Value)
                        {
                            controller.ModelState.AddModelError(error.Key, message);
                        }
                    }
                    return;
                }
            }

            controller.ModelState.AddModelError(string.Empty,
                $"İşlem başarısız: {(int)responseMessage.StatusCode} {responseMessage.ReasonPhrase}");
        }
    }
}