using BikeShopManager.AppCore.Interfaces.Connection;
using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.Infrastructure.Services.Repositories.Stock.Abstract;
using Dapper;

namespace BikeShopManager.Infrastructure.Services.Repositories.Stock;

public class StockImageRepository : StockRepositoryBase<Image>
{
    private readonly IDbSession _dbSession;

    public StockImageRepository(IDbSession dbSession)
        : base(dbSession)
    {
        _dbSession = dbSession;
    }

    protected override string GetTableName()
    {
        return "Images";
    }

    public override async Task<int> AddAsync(Image obj)
    {
        string sqlQuery =
            @$"INSERT INTO {GetTableCompleteName()} (ArticleId, BikeModelId, Url, ImageName)
                OUTPUT INSERTED.ID
                VALUES(@ArticleId, @BikeModelId, @Url, @ImageName)";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@ArticleId", obj.ArticleId);
        parameters.Add("@BikeModelId", obj.BikeModelId);
        parameters.Add("@Url", obj.Url);
        parameters.Add("@ImageName", obj.ImageName);

        return await _dbSession.Connection.ExecuteScalarAsync<int>(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );
    }

    public override async Task<Image?> GetAsync(int id)
    {
        string sqlQuery =
            @$"SELECT Id, ArticleId, BikeModelId, Url, ImageName, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}
                WHERE {GetTableCompleteName()}.Id=@Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);

        return await _dbSession.Connection.QuerySingleOrDefaultAsync<Image>(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );
    }

    public override async Task<Image?> GetAsync(string imageName)
    {
        string sqlQuery =
            @$"SELECT Id, ArticleId, BikeModelId, Url, ImageName, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}
                WHERE {GetTableCompleteName()}.ImageName=@ImageName";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@ImageName", imageName);

        return await _dbSession.Connection.QuerySingleOrDefaultAsync<Image>(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );
    }

    public override async Task<IEnumerable<Image>> GetAsync()
    {
        string sqlQuery =
            @$"SELECT Id, ArticleId, BikeModelId, Url, ImageName, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}";

        return await _dbSession.Connection.QueryAsync<Image>(
            sqlQuery,
            transaction: _dbSession.Transaction
        );
    }

    public override async Task<bool> UpdateAsync(int id, Image obj)
    {
        string sqlQuery =
            @$"UPDATE {GetTableCompleteName()} 
                            SET ArticleId=@ArticleId, BikeModelId=@BikeModelId, Url=@Url, ImageName=@ImageName, UpdatedAt=@UpdatedAt
                            WHERE {GetTableCompleteName()}.Id=@Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);
        parameters.Add("@ArticleId", obj.ArticleId);
        parameters.Add("@BikeModelId", obj.BikeModelId);
        parameters.Add("@Url", obj.Url);
        parameters.Add("@ImageName", obj.ImageName);
        parameters.Add("@UpdatedAt", DateTime.UtcNow);

        int rows = await _dbSession.Connection.ExecuteAsync(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );

        return rows is not 0;
    }

    public override async Task<bool> ExistAsync(Image obj)
    {
        /*
        //Check id (if id is 0, it means that the object is not an object from the database)
        if (obj.Id != 0)
        {
            Image? image = await GetAsync(obj.Id);
            return obj.Equals(image);
        }

        //Check if another object with the same name and same EAN already exists in the database
        string sqlQuery = @$"SELECT Id FROM {GetTableCompleteName()} WHERE ImageName=@ImageName";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@ImageName", obj.ImageName);

        int value = await _dbSession.Connection.ExecuteScalarAsync<int>(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );

        return value is not 0;
        */
        return false;
    }

    public override async Task<bool> ExistAndDifAsync(int id, Image obj)
    {
        /*
        //Check if another object with the same name and same EAN already exists in the database
        string sqlQuery = @$"SELECT Id FROM {GetTableCompleteName()} WHERE ImageName=@ImageName";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@ImageName", obj.ImageName);

        int value = await _dbSession.Connection.ExecuteScalarAsync<int>(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );

        if (value is not 0 && value != id)
            return true;
        */
        return false;
    }
}
