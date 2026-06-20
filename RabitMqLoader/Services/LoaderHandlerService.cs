using RabitMqLoader.IService;
using RabitMqLoader.Models;

namespace RabitMqLoader.Services
{
    public class LoaderHandlerService : ILoaderHandlerService
    {
        public LoaderMessage[] CreateBatch(int count)
        {
            var messages = new LoaderMessage[count];

            var machineName = Environment.MachineName;
            var source = "LoaderApi";
            var now = DateTime.UtcNow;

            for (int i = 0; i < count; i++)
            {
                messages[i] = new LoaderMessage
                {
                    RequestId = Guid.NewGuid(),
                    CreatedAt = now,
                    MachineName = machineName,
                    Source = source,
                };
            }

            return messages;
        }
    }
}
