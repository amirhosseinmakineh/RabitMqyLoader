using RabitMqLoader.Models;

namespace RabitMqLoader.IService
{
    public interface ILoaderHandlerService
    {
        LoaderMessage[] CreateBatch(int count);
    }
}
