using Mas.Api.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Mas.Api.Core.Implementation
{
    public static class ResponseMapper
    {
        public static IActionResult MapResponse(ActionResponse response)
        {
            if (response == null)
            {
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }

            if (response.Success)
            {
                return new OkObjectResult(response.Value);
            }

            return response.StatusCode switch
            {
                (int)HttpStatusCode.BadRequest => new BadRequestObjectResult(response.Message),
                (int)HttpStatusCode.Forbidden => new ContentResult()
                {
                    Content = response.Message,
                    StatusCode = (int)HttpStatusCode.Forbidden,
                },
                (int)HttpStatusCode.NotFound => new NotFoundObjectResult(response.Message),
                (int)HttpStatusCode.UnprocessableEntity => new UnprocessableEntityObjectResult(response.Message),
                (int)HttpStatusCode.InternalServerError => new ObjectResult(response.Message),
                _ => new ObjectResult("Unknown error") { StatusCode = (int)HttpStatusCode.InternalServerError }
            };
        }
    }
}
