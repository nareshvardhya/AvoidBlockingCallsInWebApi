//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace AvoidBlockingCallsInWebApi.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class TestController : ControllerBase
//    {
//    }
//}


using Microsoft.AspNetCore.Mvc;

namespace SyncAndAsyncBasics.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        // ❌ Blocking API (BAD)
        [HttpGet("blocking")]
        public string GetBlocking()
        {
            Thread.Sleep(5000); // blocks thread
            return "Blocking API Response after 5 sec";
        }

        // Non-blocking API (GOOD)
        [HttpGet("nonblocking")]
        public async Task<string> GetNonBlocking()
        {
            await Task.Delay(5000); // non-blocking
            return "Non-Blocking API Response after 5 sec";
        }
    }
}