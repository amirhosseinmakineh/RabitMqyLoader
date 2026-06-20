using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RabitMqLoader.IService;
using RabitMqLoader.Models;
using System.Threading.Tasks;

namespace RabitMqLoader.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoadHandlerController : ControllerBase
    {
        private readonly IRabitmqPublisher publisher;
        private readonly ILoaderHandlerService loaderHandlerService;
        public LoadHandlerController(IRabitmqPublisher publisher, ILoaderHandlerService loaderHandlerService)
        {
            this.publisher = publisher;
            this.loaderHandlerService = loaderHandlerService;
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync(CancellationToken cancellationToken)
        {
            var result = loaderHandlerService.CreateBatch(2000);

            await publisher.PublishBatchAsync(result,cancellationToken);
            return Ok(result);
        }
    }
}
