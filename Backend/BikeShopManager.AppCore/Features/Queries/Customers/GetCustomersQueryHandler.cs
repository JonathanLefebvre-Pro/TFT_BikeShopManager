using System.Text.RegularExpressions;
using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Queries;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities;
using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.Domain.ValueObjects.Shared;

namespace BikeShopManager.AppCore.Features.Queries.Customers;

public class GetCustomersQueryHandler
    : IQueryHandlerAsync<GetCustomersQuery, PageResponse<Customer>>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUserRepository _userRepository;

    public GetCustomersQueryHandler(
        ICustomerRepository customerRepository,
        IUserRepository userRepository
    )
    {
        _customerRepository = customerRepository;
        _userRepository = userRepository;
    }

    public async Task<Result<PageResponse<Customer>>> HandleAsync(
        GetCustomersQuery query,
        CancellationToken cancellationToken
    )
    {
        int pageNumber = Math.Max(1, query.PageNumber);
        int pageSize = Math.Clamp(query.PageSize, 1, 50);

        int offset = (pageNumber - 1) * pageSize;
        int limit = pageSize;

        if (query.Keywords == null || query.Keywords.Length is 0)
            return await GetWithoutSearch(offset, limit, pageSize, pageNumber, cancellationToken);
        else
            return await GetWithSearch(
                query.Keywords,
                offset,
                limit,
                pageSize,
                pageNumber,
                cancellationToken
            );
    }

    private async Task<Result<PageResponse<Customer>>> GetWithSearch(
        string keywordString,
        int offset,
        int limit,
        int pageSize,
        int pageNumber,
        CancellationToken cancellationToken
    )
    {
        string keyword = Regex.Replace(keywordString.Trim(), @"\s+", " ");
        string[] keywords = keyword.Split(' ');

        int totalRecords = await _userRepository.GetUsersCount(keywords, cancellationToken);
        IEnumerable<User> users = await _userRepository.GetUsers(offset, limit, keywords);
        if (users is null || users.Count() <= 0)
            return Result<PageResponse<Customer>>.Failure(UserError.NotFound);

        //For each users, get his customer
        List<Customer> customers = new List<Customer>();
        foreach (User user in users)
        {
            Customer? customer = await _customerRepository.GetCustomerByUserId(
                user.Id,
                cancellationToken
            );
            if (customer is not null)
            {
                customer.UpdateUser(user);
                customers.Add(customer);
            }
        }

        if (customers.Count() is 0)
            return Result<PageResponse<Customer>>.Failure(CustomerError.NotFound);

        PageResponse<Customer> response = PageResponse<Customer>.Create(
            customers,
            pageNumber,
            pageSize,
            (int)Math.Ceiling(totalRecords / (double)pageSize),
            totalRecords
        );

        return Result<PageResponse<Customer>>.Success(response);
    }

    private async Task<Result<PageResponse<Customer>>> GetWithoutSearch(
        int offset,
        int limit,
        int pageSize,
        int pageNumber,
        CancellationToken cancellationToken
    )
    {
        int totalRecords = await _customerRepository.GetCustomersCount(cancellationToken);
        IEnumerable<Customer> customers = await _customerRepository.GetCustomers(
            offset,
            limit,
            cancellationToken
        );

        if (customers is null || customers.Count() <= 0)
            return Result<PageResponse<Customer>>.Failure(CustomerError.NotFound);

        foreach (Customer customer in customers)
        {
            //TODO : Cancel query if one customer has no user ???? This could be a problem - other solution ?
            User? user = await _userRepository.GetUserById(customer.UserId, cancellationToken);
            //if (user is null)
            //return Result<IEnumerable<Customer>>.Failure(UserError.NotFound);
            if (user is not null)
                customer.UpdateUser(user);
        }

        PageResponse<Customer> response = PageResponse<Customer>.Create(
            customers,
            pageNumber,
            pageSize,
            (int)Math.Ceiling(totalRecords / (double)pageSize),
            totalRecords
        );

        return Result<PageResponse<Customer>>.Success(response);
    }
}
