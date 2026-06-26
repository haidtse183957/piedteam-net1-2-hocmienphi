using Microsoft.AspNetCore.Mvc;
using piedteam_net1_2_hocmienphi.repository;
using piedteam_net1_2_hocmienphi.repository.entity;
using piedteam_net1_2_hocmienphi.service.User;

namespace piedteam_net1_2_hocmienphi.api.Controller;

[ApiController]
[Route("[controller]")]

public class UserController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    
    public UserController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public IActionResult GetAll(
        string? Searchterm,
        int PageIndex = 1,
        int PageSize = 10)
    {
        var query = _dbContext.Users.Where(m => m.IsDeleted == false);

        if (!string.IsNullOrWhiteSpace(Searchterm))
        {
            var cleanSearchterm = Searchterm.Trim().ToLower();
            query = query.Where(m =>
                m.FirstName.Contains(cleanSearchterm)
                || m.LastName.Contains(cleanSearchterm)
                || m.Email.Contains(cleanSearchterm));
        };

        query = query.OrderBy(x => x.Email);

        var selectedQuery = query.Select(x => new Response.GetUserResponse()
        {
            FirstName = x.FirstName,
            LastName = x.LastName,
            Email = x.Email,
        });

        selectedQuery = selectedQuery
            .Skip((PageIndex - 1) * PageSize)
            .Take(PageSize);

        return Ok();
    }

    [HttpPost]
    public IActionResult CreateMarket(Resquest.ResquestUser requestBody)
    {
        var newMarket = new User()
        {
            Id = Guid.NewGuid(),
            FirstName = requestBody.FirstName,
            LastName = requestBody.LastName,
            Email = requestBody.Email,
        };
        return Ok ();
    }

    [HttpGet("{id}")]
    public IActionResult GetMarket(Guid id)
    {
        var query = _dbContext.Users.Where(m => m.IsDeleted == false);
        
        query =  query.Where(m => m.Id.Equals(id));

        var selectQuery = query.Select(x => new Response.GetUserResponse()
        {
            FirstName = x.FirstName,
            LastName = x.LastName,
            Email = x.Email,
        });
        var result = selectQuery.FirstOrDefault();
        return Ok();
    }
}
