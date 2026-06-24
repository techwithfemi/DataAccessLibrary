using DataAccess.DbAccess;

namespace DataAccess.Services;

//Repository
public class ServicesData<T> : IServicesData<T>
{
    private readonly ISqlDataAccess _db;

    public ServicesData(ISqlDataAccess db)
    {
        _db = db;
    }

    public Task<IEnumerable<T>> GetAll(string sql, string commandType, dynamic param, string connectionId) =>
        (commandType == "sproc")
            ? _db.LoadData<T, dynamic>(sql, param, connectionId)
            : _db.LoadDataText<T, dynamic>(sql, param, connectionId);

    public async Task<T?> GetById<Q>(string sql, Q id, string commandType, dynamic param, string connectionId)
    {
        List<T> results = new();

        if (commandType == "sproc")
        {
            results = (await _db.LoadData<T, dynamic>(sql, param, connectionId)).ToList();
            return results.FirstOrDefault();
        }

        results = (await _db.LoadDataText<T, dynamic>(sql, param, connectionId)).ToList();
        return results.FirstOrDefault();
    }

    public Task Insert(string sql, T entity, string commandType, dynamic param, string connectionId) =>
        (commandType == "sproc")
            ? _db.SaveData(sql, param, connectionId)
            : _db.SaveDataText(sql, param, connectionId);

    public Task Update(string sql, T entity, string commandType, dynamic param, string connectionId) =>
        (commandType == "sproc")
            ? _db.SaveData(sql, entity, connectionId)
            : _db.SaveDataText(sql, entity, connectionId);

    public Task Delete<Q>(string sql, Q id, string commandType, dynamic param, string connectionId) =>
        (commandType == "sproc")
            ? _db.SaveData(sql, param, connectionId)
            : _db.SaveDataText(sql, param, connectionId);
}
