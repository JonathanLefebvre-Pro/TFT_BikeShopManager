using BikeShopManager.AppCore.Interfaces.Connection;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities;
using Dapper;

namespace BikeShopManager.Infrastructure.Services.Repositories;

public class UserRepository(IDbSession DbSession) : IUserRepository
{
    private const string _tableName = @"Persons.Users";

    public async Task<int> CreateUser(User user)
    {
        string insertUserSqlQuery =
            @$"INSERT INTO @TableName (FirstName, LastName, Email, PhoneNumber, Address, City, ZipCode, Country, BirthDate, AllowMarketing) 
                    OUTPUT INSERTED.ID
                    VALUES (@FirstName, @LastName, @Email, @PhoneNumber, @Address, @City, @ZipCode, @Country, @BirthDate, @AllowMarketing)";
        DynamicParameters insertUserParameters = new DynamicParameters();
        insertUserParameters.Add("@TableName", _tableName);
        insertUserParameters.Add("@FirstName", user.FirstName);
        insertUserParameters.Add("@LastName", user.LastName);
        insertUserParameters.Add("@Email", user.Email);
        insertUserParameters.Add("@PhoneNumber", user.PhoneNumber);
        insertUserParameters.Add("@Address", user.Address);
        insertUserParameters.Add("@City", user.City);
        insertUserParameters.Add("@ZipCode", user.ZipCode);
        insertUserParameters.Add("@Country", user.Country);
        insertUserParameters.Add("@BirthDate", user.BirthDate);
        insertUserParameters.Add("@AllowMarketing", user.AllowMarketing);

        return await DbSession.Connection.ExecuteScalarAsync<int>(
            insertUserSqlQuery,
            insertUserParameters,
            DbSession.Transaction
        );
    }

    public async Task<User?> GetUserById(int id)
    {
        string userSqlQuery =
            @$"SELECT Id, FirstName, LastName , Email , PhoneNumber , Address , City , ZipCode , Country , BirthDate , AllowMarketing, CreatedAt, UpdatedAt
                FROM @TableName WHERE @TableName.Id = @UserId";
        DynamicParameters userParameters = new DynamicParameters();
        userParameters.Add("@TableName", _tableName);
        userParameters.Add("@UserId", id);

        return await DbSession.Connection.QuerySingleOrDefaultAsync<User>(
            userSqlQuery,
            userParameters,
            DbSession.Transaction
        );
    }

    public async Task<ExistingUser?> GetUserByMail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        string getUserSqlQuery =
            @$"SELECT Id, FirstName, LastName, Email, BirthDate 
                    FROM @TableName
                    WHERE Email=@Email";
        DynamicParameters getUserParameters = new DynamicParameters();
        getUserParameters.Add("@TableName", _tableName);
        getUserParameters.Add("@Email", email);

        return await DbSession.Connection.QuerySingleOrDefaultAsync<ExistingUser>(
            getUserSqlQuery,
            getUserParameters,
            DbSession.Transaction
        );
    }

    public async Task<IEnumerable<User>> GetUsers(int offset, int limit, string[]? keywords = null)
    {
        string getUserSqlQuery = @$"SELECT Id, ";

        string[] headers =
        [
            "FirstName",
            "LastName",
            "Email",
            "PhoneNumber",
            "Address",
            "City",
            "ZipCode",
            "Country",
            "BirthDate",
        ];
        for (int i = 0; i < headers.Length; i++)
            getUserSqlQuery += headers[i] + ", ";

        getUserSqlQuery +=
            @$"AllowMarketing, CreatedAt, UpdatedAt 
                FROM @TableName";

        if (keywords != null && keywords.Length > 0)
        {
            getUserSqlQuery += @" WHERE (";

            for (int k = 0; k < keywords.Length; k++)
            {
                if (k > 0)
                    getUserSqlQuery += @"AND (";

                for (int i = 0; i < headers.Length; i++)
                {
                    if (i == 0)
                    {
                        getUserSqlQuery += headers[i] + @$" LIKE @Keyword{k} ";
                        continue;
                    }

                    getUserSqlQuery += @"OR " + headers[i] + @$" LIKE @Keyword{k} ";

                    if (i == headers.Length - 1)
                        getUserSqlQuery += @")";
                }
            }
        }

        getUserSqlQuery +=
            @$"ORDER BY Id
            OFFSET @Offset ROWS FETCH NEXT @Limit ROWS ONLY";

        DynamicParameters getUserParameters = new DynamicParameters();
        getUserParameters.Add("@TableName", _tableName);
        getUserParameters.Add("@Offset", offset);
        getUserParameters.Add("@Limit", limit);

        if (keywords != null && keywords.Length > 0)
        {
            for (int k = 0; k < keywords.Length; k++)
                getUserParameters.Add(@$"@Keyword{k}", "%" + keywords[k] + "%");
        }

        return await DbSession.Connection.QueryAsync<User>(
            getUserSqlQuery,
            getUserParameters,
            DbSession.Transaction
        );
    }

    public async Task<int> GetUsersCount(string[] keywords)
    {
        if (keywords is null || keywords.Length is 0)
            return 0;

        string getUserSqlQuery = @$"SELECT COUNT(*) ";

        string[] headers =
        [
            "FirstName",
            "LastName",
            "Email",
            "PhoneNumber",
            "Address",
            "City",
            "ZipCode",
            "Country",
            "BirthDate",
        ];

        getUserSqlQuery +=
            @$"FROM @TableName
                WHERE (";

        for (int k = 0; k < keywords.Length; k++)
        {
            if (k > 0)
                getUserSqlQuery += @"AND (";

            for (int i = 0; i < headers.Length; i++)
            {
                if (i == 0)
                {
                    getUserSqlQuery += headers[i] + @$" LIKE @Keyword{k} ";
                    continue;
                }

                getUserSqlQuery += @"OR " + headers[i] + @$" LIKE @Keyword{k} ";

                if (i == headers.Length - 1)
                    getUserSqlQuery += @")";
            }
        }

        DynamicParameters getUserParameters = new DynamicParameters();
        getUserParameters.Add("@TableName", _tableName);
        for (int k = 0; k < keywords.Length; k++)
            getUserParameters.Add(@$"@Keyword{k}", "%" + keywords[k] + "%");

        return await DbSession.Connection.ExecuteScalarAsync<int>(
            getUserSqlQuery,
            getUserParameters,
            DbSession.Transaction
        );
    }

    public async Task<int> GetUsersCount()
    {
        string getUserSqlQuery = @$"SELECT COUNT(*) FROM @TableName";
        DynamicParameters getUserParameters = new DynamicParameters();
        getUserParameters.Add("@TableName", _tableName);

        return await DbSession.Connection.ExecuteScalarAsync<int>(
            getUserSqlQuery,
            getUserParameters,
            DbSession.Transaction
        );
    }

    public async Task<bool> IsUserExist(int id)
    {
        string userSqlQuery = @$"SELECT Id FROM @TableName WHERE @TableName.Id = @UserId";
        DynamicParameters userParameters = new DynamicParameters();
        userParameters.Add("@UserId", id);
        userParameters.Add("@TableName", _tableName);

        int userId = await DbSession.Connection.QuerySingleOrDefaultAsync<int>(
            userSqlQuery,
            userParameters,
            DbSession.Transaction
        );

        return userId is not 0;
    }

    public async Task<bool> UpdateUser(int id, User user)
    {
        string userSqlQuery =
            @$"UPDATE @TableName 
                SET FirstName=@FirstName, 
                LastName=@LastName, 
                Email=@Email, 
                PhoneNumber=@PhoneNumber, 
                Address=@Address, 
                City=@City, 
                ZipCode=@ZipCode, 
                Country=@Country, 
                BirthDate=@BirthDate, 
                AllowMarketing=@AllowMarketing, 
                UpdatedAt=@UpdatedAt 
                WHERE @TableName.Id = @Id";

        DynamicParameters userParameters = new DynamicParameters();
        userParameters.Add("@TableName", _tableName);
        userParameters.Add("@Id", id);
        userParameters.Add("@FirstName", user.FirstName);
        userParameters.Add("@LastName", user.LastName);
        userParameters.Add("@Email", user.Email);
        userParameters.Add("@PhoneNumber", user.PhoneNumber);
        userParameters.Add("@Address", user.Address);
        userParameters.Add("@City", user.City);

        userParameters.Add("@ZipCode", user.ZipCode);
        userParameters.Add("@Country", user.Country);
        userParameters.Add("@BirthDate", user.BirthDate);
        userParameters.Add("@AllowMarketing", user.AllowMarketing);
        userParameters.Add("@UpdatedAt", DateTime.UtcNow);

        int rows = await DbSession.Connection.ExecuteAsync(
            userSqlQuery,
            userParameters,
            DbSession.Transaction
        );

        return rows is not 0;
    }
}
