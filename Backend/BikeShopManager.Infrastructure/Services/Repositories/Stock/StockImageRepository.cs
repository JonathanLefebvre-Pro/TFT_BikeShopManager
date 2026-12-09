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

    public override async Task<int> AddAsync(Image obj, CancellationToken cancellationToken)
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
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public override async Task<Image?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"SELECT Id, ArticleId, BikeModelId, Url, ImageName, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}
                WHERE {GetTableCompleteName()}.Id=@Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);

        return await _dbSession.Connection.QuerySingleOrDefaultAsync<Image>(
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public override async Task<IEnumerable<Image>> GetByNameAsync(
        string imageName,
        CancellationToken cancellationToken
    )
    {
        string sqlQuery =
            @$"SELECT Id, ArticleId, BikeModelId, Url, ImageName, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}
                WHERE {GetTableCompleteName()}.ImageName=@ImageName
                ORDER BY {GetTableCompleteName()}.Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@ImageName", imageName);

        return await _dbSession.Connection.QueryAsync<Image>(
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public override async Task<IEnumerable<Image>> GetAsync(CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"SELECT Id, ArticleId, BikeModelId, Url, ImageName, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}";

        return await _dbSession.Connection.QueryAsync<Image>(
            new CommandDefinition(
                sqlQuery,
                transaction: _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public override async Task<bool> UpdateAsync(
        int id,
        Image obj,
        CancellationToken cancellationToken
    )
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
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );

        return rows is not 0;
    }

    // Duplicate ImageName are allowed (ex : several products can have a "Vue de face" image) :
    // no unique constraint in SQL, so there is no duplicate check
    public override Task<bool> ExistAsync(Image obj, CancellationToken cancellationToken)
    {
        return Task.FromResult(false);
    }

    // Duplicate ImageName are allowed : see ExistAsync
    public override Task<bool> ExistAndDifAsync(
        int id,
        Image obj,
        CancellationToken cancellationToken
    )
    {
        return Task.FromResult(false);
    }
}
