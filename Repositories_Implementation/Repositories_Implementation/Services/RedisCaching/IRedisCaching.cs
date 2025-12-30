namespace Repositories_Implementation.Services.RedisCashing
{
    public interface IRedisCaching
    {
        Task<T?> GetEmployeeData<T>(string key);
        Task SetData<T>(string key, T data);
    }
}
