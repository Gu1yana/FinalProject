using System.Text.Json;
using System.Net;

namespace FinalProject.Extensions
{
	public class GlobalExceptionHandler
	{
		private readonly RequestDelegate _next;

		public GlobalExceptionHandler(RequestDelegate next)
		{
			_next = next;
		}

		public async Task InvokeAsync(HttpContext context)
		{
			try
			{
				await _next.Invoke(context);
			}
			catch (Exception ex)
			{
				await HandleExceptionAsync(context, ex);
			}
		}

		private async Task HandleExceptionAsync(HttpContext context, Exception exception)
		{
			context.Response.ContentType = "application/json";
			context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

			var response = new
			{
				StatusCode = context.Response.StatusCode,
				Message = "Serverdə gözlənilməyən xəta baş verdi."
			};

			var json = JsonSerializer.Serialize(response);

			await context.Response.WriteAsync(json);
		}
	}
}
