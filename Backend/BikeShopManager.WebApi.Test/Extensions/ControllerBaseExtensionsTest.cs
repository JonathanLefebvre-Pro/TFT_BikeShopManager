using System.Reflection;
using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.Domain.Entities.Stock;
using BikeShopManager.WebApi.Extensions.Controller;
using Microsoft.AspNetCore.Mvc;

namespace BikeShopManager.WebApi.Test;

public class ControllerBaseExtensionsTest
{
    /// <summary>
    /// Empty controller used only to call the <c>FromResult</c> extension methods on a real <see cref="ControllerBase"/>.
    /// </summary>
    private sealed class TestController : ControllerBase;

    private readonly TestController _controller = new();

    /// <summary>
    /// Test cases pairing a label, an error and the HTTP status code it is expected to produce.
    /// </summary>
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

    /// <summary>
    /// Checks that <c>ToStatusCode</c> returns the expected HTTP status for each kind of error listed in <see cref="StatusCases"/>.
    /// </summary>
    [Theory]
    [MemberData(nameof(StatusCases))]
    public void ToStatusCode_ShouldDependOnTheErrorKind(string label, Error error, int expected)
    {
        _ = label;

        Assert.Equal(expected, error.ToStatusCode());
    }

    /// <summary>
    /// Checks by reflection that every error exposed by the error catalogs (except <see cref="AuthError"/>,
    /// mapped by its full code) has a kind explicitly handled by <c>ToStatusCode</c>.
    /// </summary>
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

    /// <summary>
    /// Checks that a successful <see cref="Result"/> without data is turned into a 204 No Content.
    /// </summary>
    [Fact]
    public void FromResult_Success_ShouldReturnNoContent()
    {
        Assert.IsType<NoContentResult>(_controller.FromResult(Result.Success()));
    }

    /// <summary>
    /// Checks that a successful <see cref="Result{T}"/> is turned into a 200 OK carrying its data.
    /// </summary>
    [Fact]
    public void FromResultOfT_Success_ShouldReturnOkWithData()
    {
        var actionResult = _controller.FromResult(Result<int>.Success(42));

        var ok = Assert.IsType<OkObjectResult>(actionResult);
        Assert.Equal(42, ok.Value);
    }

    /// <summary>
    /// Checks that a failed <see cref="Result"/> is turned into an <see cref="ObjectResult"/> with the error as body
    /// and the status code matching that error (here 409).
    /// </summary>
    [Fact]
    public void FromResult_Failure_ShouldReturnTheErrorWithItsStatusCode()
    {
        var actionResult = _controller.FromResult(Result.Failure(StockError<Brand>.AlreadyExists));

        var objectResult = Assert.IsType<ObjectResult>(actionResult);
        Assert.Equal(409, objectResult.StatusCode);
        Assert.Equal(StockError<Brand>.AlreadyExists, objectResult.Value);
    }

    /// <summary>
    /// Checks that a failed <see cref="Result{T}"/> is turned into an <see cref="ObjectResult"/> with the error as body
    /// and the status code matching that error (here 404).
    /// </summary>
    [Fact]
    public void FromResultOfT_Failure_ShouldReturnTheErrorWithItsStatusCode()
    {
        var actionResult = _controller.FromResult(Result<int>.Failure(StockError<Brand>.NotFound));

        var objectResult = Assert.IsType<ObjectResult>(actionResult);
        Assert.Equal(404, objectResult.StatusCode);
        Assert.Equal(StockError<Brand>.NotFound, objectResult.Value);
    }
}
