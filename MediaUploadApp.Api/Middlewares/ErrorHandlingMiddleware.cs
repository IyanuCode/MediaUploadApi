
namespace MediaUploadApp.Api.Middlewares
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _requestDelegate; // next middleware in the pipeline 
        private readonly ILogger<ErrorHandlingMiddleware> _logger; // logger for logging errors
                                                                   // Lets me log exceptions with ASP.NET Core's logging system.

        public ErrorHandlingMiddleware(RequestDelegate requestDelegate, ILogger<ErrorHandlingMiddleware> logger)
        {
            _requestDelegate = requestDelegate;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _requestDelegate(context);// Call the next middleware
                // Run the next middleware (e.g., routing, controllers, etc.)
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Sorry!!! An Error Just Occurred."); //Log the exception

                // Set HTTP response status to 500 (Internal Server Error).
                context.Response.StatusCode = 500; // set response status

                 // Send a JSON response back to the client.
                await context.Response.WriteAsJsonAsync(new { message = "Something went wrong!" });


            }
        }
    }
}