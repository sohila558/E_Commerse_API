namespace AspNetCoreForBeginners.Middelwares
{
    public class RateLimitingMiddleware
    {
        private readonly RequestDelegate _next;

        private static int _counter = 0;
        private static DateTime _lastRequestedDate = DateTime.Now;

        public RateLimitingMiddleware(RequestDelegate next) 
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context) 
        {
            _counter++;
            if (DateTime.Now.Subtract(_lastRequestedDate).Seconds > 10) 
            {
                _counter = 1;
                _lastRequestedDate = DateTime.Now;
                await _next(context);
            }
            else 
            {
                if(_counter > 5) 
                {
                    _lastRequestedDate = DateTime.Now;
                    await context.Response.WriteAsync("Rate limit excceded");
                }
                else
                {
                    _lastRequestedDate = DateTime.Now;
                    await _next(context);
                }
            }
        }
    }
}
