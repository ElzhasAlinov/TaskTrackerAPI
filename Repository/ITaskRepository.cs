using TaskTrackerAPI.Models;

namespace TaskTrackerAPI.Repository;

public interface ITaskRepository
{
    IEnumerable<BaseTask> GetAll();
    BaseTask? GetById(Guid id);
    void Add(BaseTask task);
}