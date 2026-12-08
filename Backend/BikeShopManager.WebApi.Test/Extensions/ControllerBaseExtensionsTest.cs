using System.Reflection;
using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Extensions.Controller;
using Microsoft.AspNetCore.Mvc;

namespace BikeShopManager.WebApi.Test;

public class ControllerBaseExtensionsTest
{
    private sealed class TestController : ControllerBase;

    private readonly TestController _controller = new();

    public static TheoryData<string, Error, int> StatusCases =>
        new()
        {
            { "Élément introuvable (stock)", StockError<Brand>.NotFound, 404 },
            { "Élément introuvable (client)", CustomerError.NotFound, 404 },
            { "Table vide", StockError<Brand>.Empty, 404 },
            { "Doublon", StockError<Brand>.AlreadyExists, 409 },
            {
                "Suppression d'un élément utilisé",
                StockError<Brand>.InUse(new Dictionary<string, int> { ["Articles"] = 3 }),
                409
            },
            { "Validateur d'entité", StockError<Brand>.ValidationError, 422 },
            {
                "Validateur d'entité avec détails",
                StockError<Brand>.FromValidation(
                    new Dictionary<string, string[]>
                    {
                        ["CategoryId"] = ["Category id does not exists."],
                    }
                ),
                422
            },
            { "Mauvais mot de passe actuel", EmployeeError.InvalidPassword, 400 },
            { "Connexion refusée", AuthError.NotAuthorized, 401 },
            { "Jeton invalide", AuthError.NotValidToken, 401 },
            { "Exception", new Error("Error.Exception", "FK_Articles_Brands"), 500 },
            { "Ajout sans effet", StockError<Brand>.NotInserted, 500 },
            { "Modification sans effet", StockError<Brand>.NotUpdated, 500 },
            { "Suppression sans effet", StockError<Brand>.NotDeleted, 500 },
            { "Activation sans effet", StockError<Article>.NotEnabled, 500 },
            { "Désactivation sans effet", CustomerError.NotDisabled, 500 },
            { "Code inconnu", new Error("SomethingError.Unexpected", "?"), 500 },
        };

    [Theory]
    [MemberData(nameof(StatusCases))]
    public void ToStatusCode_ShouldDependOnTheErrorKind(string label, Error error, int expected)
    {
        _ = label;

        Assert.Equal(expected, error.ToStatusCode());
    }

    [Fact]
    public void ToStatusCode_EveryCatalogError_ShouldHaveAnExplicitMapping()
    {
        // A new error kind must be mapped on purpose in ToStatusCode, not fall back to 500 by accident
        string[] mappedKinds =
        [
            "NotFound",
            "TableIsEmpty",
            "AlreadyExists",
            "InUse",
            "ValidationError",
            "InvalidPassword",
            "Exception",
            "NotInserted",
            "NotUpdated",
            "NotDeleted",
            "NotEnabled",
            "NotDisabled",
            "Null",
            "None",
        ];
        Type[] catalogs =
        [
            typeof(AuthError),
            typeof(CustomerError),
            typeof(EmployeeError),
            typeof(EmployeeRoleError),
            typeof(RoleError),
            typeof(UserError),
            typeof(StockError<Brand>),
        ];

        var errors = catalogs
            .SelectMany(catalog => catalog.GetProperties(BindingFlags.Public | BindingFlags.Static))
            .Where(property => property.PropertyType == typeof(Error))
            .Select(property => (Error)property.GetValue(null)!)
            .ToList();

        Assert.NotEmpty(errors);
        Assert.All(
            errors.Where(error => !error.Code.StartsWith("AuthError.")),
            error => Assert.Contains(error.Code[(error.Code.LastIndexOf('.') + 1)..], mappedKinds)
        );
    }

    [Fact]
    public void FromResult_Success_ShouldReturnNoContent()
    {
        Assert.IsType<NoContentResult>(_controller.FromResult(Result.Success()));
    }

    [Fact]
    public void FromResultOfT_Success_ShouldReturnOkWithData()
    {
        var actionResult = _controller.FromResult(Result<int>.Success(42));

        var ok = Assert.IsType<OkObjectResult>(actionResult);
        Assert.Equal(42, ok.Value);
    }

    [Fact]
    public void FromResult_Failure_ShouldReturnTheErrorWithItsStatusCode()
    {
        var actionResult = _controller.FromResult(Result.Failure(StockError<Brand>.AlreadyExists));

        var objectResult = Assert.IsType<ObjectResult>(actionResult);
        Assert.Equal(409, objectResult.StatusCode);
        Assert.Equal(StockError<Brand>.AlreadyExists, objectResult.Value);
    }

    [Fact]
    public void FromResultOfT_Failure_ShouldReturnTheErrorWithItsStatusCode()
    {
        var actionResult = _controller.FromResult(Result<int>.Failure(StockError<Brand>.NotFound));

        var objectResult = Assert.IsType<ObjectResult>(actionResult);
        Assert.Equal(404, objectResult.StatusCode);
        Assert.Equal(StockError<Brand>.NotFound, objectResult.Value);
    }
}
