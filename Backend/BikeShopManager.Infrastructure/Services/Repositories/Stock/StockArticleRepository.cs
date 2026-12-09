using BikeShopManager.AppCore.Interfaces.Connection;
using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.Infrastructure.Services.Repositories.Stock.Abstract;
using Dapper;

namespace BikeShopManager.Infrastructure.Services.Repositories.Stock;

public class StockArticleRepository : StockActivableRepositoryBase<Article>
{
    private readonly IDbSession _dbSession;

    public StockArticleRepository(IDbSession dbSession)
        : base(dbSession)
    {
        _dbSession = dbSession;
    }

    protected override string GetTableName()
    {
        return "Articles";
    }

    public override async Task<int> AddAsync(Article obj, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"INSERT INTO {GetTableCompleteName()} (Name, BrandId, Description, CategoryId, PurchasePriceExclVat, SalePriceInclVat, VatRateId, AvailableQuantity, MinQuantity, MaxQuantity, EAN)
                OUTPUT INSERTED.ID
                VALUES(@Name, @BrandId, @Description, @CategoryId, @PurchasePriceExclVat, @SalePriceInclVat, @VatRateId, @AvailableQuantity, @MinQuantity, @MaxQuantity, @EAN)";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Name", obj.Name);
        parameters.Add("@BrandId", obj.BrandId);
        parameters.Add("@Description", obj.Description);
        parameters.Add("@CategoryId", obj.CategoryId);
        parameters.Add("@PurchasePriceExclVat", obj.PurchasePriceExclVat);
        parameters.Add("@SalePriceInclVat", obj.SalePriceInclVat);
        parameters.Add("@VatRateId", obj.VatRateId);
        parameters.Add("@AvailableQuantity", obj.AvailableQuantity);
        parameters.Add("@MinQuantity", obj.MinQuantity);
        parameters.Add("@MaxQuantity", obj.MaxQuantity);
        parameters.Add("@EAN", obj.EAN);

        return await _dbSession.Connection.ExecuteScalarAsync<int>(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );
    }

    public override async Task<Article?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"SELECT Id, Name, BrandId, Description, CategoryId, PurchasePriceExclVat, SalePriceInclVat, VatRateId, AvailableQuantity, MinQuantity, MaxQuantity, EAN, IsActive, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}
                WHERE {GetTableCompleteName()}.Id=@Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);

        return await _dbSession.Connection.QuerySingleOrDefaultAsync<Article>(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );
    }

    public override async Task<IEnumerable<Article>> GetByNameAsync(
        string name,
        CancellationToken cancellationToken
    )
    {
        string sqlQuery =
            @$"SELECT Id, Name, BrandId, Description, CategoryId, PurchasePriceExclVat, SalePriceInclVat, VatRateId, AvailableQuantity, MinQuantity, MaxQuantity, EAN, IsActive, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}
                WHERE {GetTableCompleteName()}.Name=@Name
                ORDER BY {GetTableCompleteName()}.Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Name", name);

        return await _dbSession.Connection.QueryAsync<Article>(
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public override async Task<IEnumerable<Article>> GetAsync(CancellationToken cancellationToken)
    {
        string sqlQuery =
            @$"SELECT Id, Name, BrandId, Description, CategoryId, PurchasePriceExclVat, SalePriceInclVat, VatRateId, AvailableQuantity, MinQuantity, MaxQuantity, EAN, IsActive, CreatedAt, UpdatedAt
                FROM {GetTableCompleteName()}";

        return await _dbSession.Connection.QueryAsync<Article>(new CommandDefinition(
                sqlQuery,
                transaction: _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public override async Task<bool> UpdateAsync(
        int id,
        Article obj,
        CancellationToken cancellationToken
    )
    {
        string sqlQuery =
            @$"UPDATE {GetTableCompleteName()} 
                            SET Name=@Name, BrandId=@BrandId, Description=@Description, CategoryId=@CategoryId, 
                            PurchasePriceExclVat=@PurchasePriceExclVat, SalePriceInclVat=@SalePriceInclVat, 
                            VatRateId=@VatRateId, AvailableQuantity=@AvailableQuantity, MinQuantity=@MinQuantity,
                            MaxQuantity=@MaxQuantity, EAN=@EAN, UpdatedAt=@UpdatedAt
                            WHERE {GetTableCompleteName()}.Id=@Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);
        parameters.Add("@Name", obj.Name);
        parameters.Add("@BrandId", obj.BrandId);
        parameters.Add("@Description", obj.Description);
        parameters.Add("@CategoryId", obj.CategoryId);
        parameters.Add("@PurchasePriceExclVat", obj.PurchasePriceExclVat);
        parameters.Add("@SalePriceInclVat", obj.SalePriceInclVat);
        parameters.Add("@VatRateId", obj.VatRateId);
        parameters.Add("@AvailableQuantity", obj.AvailableQuantity);
        parameters.Add("@MinQuantity", obj.MinQuantity);
        parameters.Add("@MaxQuantity", obj.MaxQuantity);
        parameters.Add("@EAN", obj.EAN);
        parameters.Add("@UpdatedAt", DateTime.UtcNow);

        int rows = await _dbSession.Connection.ExecuteAsync(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );

        return rows is not 0;
    }

    public override async Task<bool> ExistAsync(Article obj, CancellationToken cancellationToken)
    {
        //Check id (if id is 0, it means that the object is not an object from the database)
        if (obj.Id != 0)
        {
            Article? article = await GetByIdAsync(obj.Id, cancellationToken);
            return obj.Equals(article);
        }

        //Check if another object with the same name and same EAN already exists in the database
        string sqlQuery = @$"SELECT Id FROM {GetTableCompleteName()} WHERE EAN=@EAN";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@EAN", obj.EAN);

        int value = await _dbSession.Connection.ExecuteScalarAsync<int>(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );

        return value is not 0;
    }

    public override async Task<bool> ExistAndDifAsync(
        int id,
        Article obj,
        CancellationToken cancellationToken
    )
    {
        //Check if another object with the same name and same EAN already exists in the database
        string sqlQuery = @$"SELECT Id FROM {GetTableCompleteName()} WHERE EAN=@EAN";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@EAN", obj.EAN);

        int value = await _dbSession.Connection.ExecuteScalarAsync<int>(
            sqlQuery,
            parameters,
            _dbSession.Transaction
        );

        if (value is not 0 && value != id)
            return true;

        return false;
    }

    public override async Task<IReadOnlyDictionary<string, int>> GetReferencesAsync(
        int id,
        CancellationToken cancellationToken
    )
    {
        string sqlQuery =
            @$"SELECT 'Images' AS TableName, COUNT(*) AS Total
                    FROM {GetSchemaName()}.Images
                    WHERE ArticleId=@Id";

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@Id", id);

        IEnumerable<(string TableName, int Total)> rows = await _dbSession.Connection.QueryAsync<(
            string TableName,
            int Total
        )>(
            new CommandDefinition(
                sqlQuery,
                parameters,
                _dbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );

        return rows.Where(row => row.Total > 0)
            .ToDictionary(row => row.TableName, row => row.Total);
    }
}
