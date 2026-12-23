using BikeShopManager.AppCore.Interfaces.Connection;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.Domain.ValueObjects;
using Dapper;

namespace BikeShopManager.Infrastructure.Services.Repositories;

public class UserRepository(IDbSession DbSession) : IUserRepository
{
    private const string _tableName = @"Persons.Users";

    public async Task<int> CreateUser(User user, CancellationToken cancellationToken)
    {
        string insertUserSqlQuery =
            @$"INSERT INTO {_tableName} (FirstName, LastName, Email, PhoneNumber, Address, City, ZipCode, Country, BirthDate, AllowMarketing) 
                    OUTPUT INSERTED.ID
                    VALUES (@FirstName, @LastName, @Email, @PhoneNumber, @Address, @City, @ZipCode, @Country, @BirthDate, @AllowMarketing)";
        DynamicParameters insertUserParameters = new DynamicParameters();
        insertUserParameters.Add("@FirstName", user.Person.FirstName);
        insertUserParameters.Add("@LastName", user.Person.LastName);
        insertUserParameters.Add("@Email", user.Contact.Email);
        insertUserParameters.Add("@PhoneNumber", user.Contact.PhoneNumber);
        insertUserParameters.Add("@Address", user.Address);
        insertUserParameters.Add("@City", user.Address.City);
        insertUserParameters.Add("@ZipCode", user.Address.ZipCode);
        insertUserParameters.Add("@Country", user.Address.Country);
        insertUserParameters.Add("@BirthDate", user.Person.BirthDate);
        insertUserParameters.Add("@AllowMarketing", user.AllowMarketing);

        return await DbSession.Connection.ExecuteScalarAsync<int>(
            new CommandDefinition(
                insertUserSqlQuery,
                insertUserParameters,
                DbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public async Task<User?> GetUserById(int id, CancellationToken cancellationToken)
    {
        string userSqlQuery =
            @$"SELECT 
                Id, AllowMarketing, CreatedAt, UpdatedAt,
                FirstName, LastName, BirthDate,
                Email, PhoneNumber,
                Address, City, ZipCode, Country
            FROM {_tableName} WHERE {_tableName}.Id = @UserId";

        DynamicParameters userParameters = new DynamicParameters();
        userParameters.Add("@UserId", id);

        IEnumerable<User> users = await DbSession.Connection.QueryAsync<User, Person, Contact, Address, User>(
            new CommandDefinition(
                userSqlQuery,
                userParameters,
                DbSession.Transaction,
                cancellationToken: cancellationToken
            ),
            (user, person, contact, address) =>
            {
                user.UpdatePerson(person);
                user.UpdateContact(contact);
                user.UpdateAddress(address);

                return user;
            },
            splitOn: "FirstName, Email, Address"
        );

        return users.SingleOrDefault();
    }

    public async Task<ExistingUser?> GetUserByMail(
        string email,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        string getUserSqlQuery =
            @$"SELECT 
                Id, 
                FirstName, LastName, BirthDate
                Email
            FROM {_tableName}
            WHERE Email=@Email";
        DynamicParameters getUserParameters = new DynamicParameters();
        getUserParameters.Add("@Email", email);

        IEnumerable<ExistingUser> existingUsers = await DbSession.Connection.QueryAsync<ExistingUser, Person, Contact, ExistingUser>(
            new CommandDefinition(
                getUserSqlQuery,
                getUserParameters,
                DbSession.Transaction,
                cancellationToken: cancellationToken
            ),
            (user, person, contact) =>
            {
                user.UpdatePerson(person);
                user.UpdateContact(contact);
                return user;
            },
            splitOn: "FirstName, Email"
        );
        return existingUsers.SingleOrDefault();
    }

    public async Task<IEnumerable<User>> GetUsers(
        int offset,
        int limit,
        string[]? keywords = null,
        CancellationToken cancellationToken = default
    )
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
                FROM {_tableName}";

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
        getUserParameters.Add("@Offset", offset);
        getUserParameters.Add("@Limit", limit);

        if (keywords != null && keywords.Length > 0)
        {
            for (int k = 0; k < keywords.Length; k++)
                getUserParameters.Add(@$"@Keyword{k}", "%" + keywords[k] + "%");
        }

        return await DbSession.Connection.QueryAsync<User>(
            new CommandDefinition(
                getUserSqlQuery,
                getUserParameters,
                DbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public async Task<int> GetUsersCount(string[] keywords, CancellationToken cancellationToken)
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
            @$"FROM {_tableName}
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
        for (int k = 0; k < keywords.Length; k++)
            getUserParameters.Add(@$"@Keyword{k}", "%" + keywords[k] + "%");

        return await DbSession.Connection.ExecuteScalarAsync<int>(
            new CommandDefinition(
                getUserSqlQuery,
                getUserParameters,
                DbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public async Task<int> GetUsersCount(CancellationToken cancellationToken)
    {
        string getUserSqlQuery = @$"SELECT COUNT(*) FROM {_tableName}";
        return await DbSession.Connection.ExecuteScalarAsync<int>(
            new CommandDefinition(
                getUserSqlQuery,
                transaction: DbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );
    }

    public async Task<bool> IsUserExist(int id, CancellationToken cancellationToken)
    {
        string userSqlQuery = @$"SELECT Id FROM {_tableName} WHERE {_tableName}.Id = @UserId";
        DynamicParameters userParameters = new DynamicParameters();
        userParameters.Add("@UserId", id);

        int userId = await DbSession.Connection.QuerySingleOrDefaultAsync<int>(
            new CommandDefinition(
                userSqlQuery,
                userParameters,
                DbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );

        return userId is not 0;
    }

    public async Task<bool> UpdateUser(int id, User user, CancellationToken cancellationToken)
    {
        string userSqlQuery =
            @$"UPDATE {_tableName} 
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
                WHERE {_tableName}.Id = @Id";

        DynamicParameters userParameters = new DynamicParameters();
        userParameters.Add("@Id", id);
        userParameters.Add("@FirstName", user.Person.FirstName);
        userParameters.Add("@LastName", user.Person.LastName);
        userParameters.Add("@Email", user.Contact.Email);
        userParameters.Add("@PhoneNumber", user.Contact.PhoneNumber);
        userParameters.Add("@Address", user.Address);
        userParameters.Add("@City", user.Address.City);

        userParameters.Add("@ZipCode", user.Address.ZipCode);
        userParameters.Add("@Country", user.Address.Country);
        userParameters.Add("@BirthDate", user.Person.BirthDate);
        userParameters.Add("@AllowMarketing", user.AllowMarketing);
        userParameters.Add("@UpdatedAt", DateTime.UtcNow);

        int rows = await DbSession.Connection.ExecuteAsync(
            new CommandDefinition(
                userSqlQuery,
                userParameters,
                DbSession.Transaction,
                cancellationToken: cancellationToken
            )
        );

        return rows is not 0;
    }
}
