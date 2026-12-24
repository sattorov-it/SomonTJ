using Application.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebAPI.Filters;

// HTTP-статус ответа берётся из ApiResponse.StatusCode
public class ApiStatusCodeFilter : IResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is ObjectResult { Value: IApiResponse response } result)
            result.StatusCode = (int)response.StatusCode;
    }

    public void OnResultExecuted(ResultExecutedContext context)
    {
    }
}
