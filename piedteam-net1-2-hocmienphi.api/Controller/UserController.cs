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
    public IActionResult GetAllUser(
        string? Searchterm = null,
        int PageIndex = 1,
        int PageSize = 10,
        string? Role = null)
    {
        var query = _dbContext.Users.Where(m => m.IsDeleted == false);

        if (!string.IsNullOrEmpty(Role))
        {
            query = query.Where(m => m.Role == Role);
        }
        
        if (!string.IsNullOrWhiteSpace(Searchterm))
        {
           
            query = query.Where(m =>
                m.FirstName.Contains(Searchterm)
                || m.LastName.Contains(Searchterm)
                || m.Email.Contains(Searchterm));
        };

        var users = query
            .Skip((PageIndex - 1) * PageSize)
            .Take(PageSize)
            .Select(x => new Response.GetUserResponse()
        {
            Id  = x.Id,
            FirstName = x.FirstName,
            LastName = x.LastName,
            Email = x.Email,
            Role =  x.Role,
        }).ToList();
        
        return Ok(users);
    }

    [HttpPost]
    public IActionResult CreateUser(Resquest.CreateUserResquest requestBody)
    {
        var user = new User()
        {
            Id = Guid.NewGuid(),
            FirstName = requestBody.FirstName,
            LastName = requestBody.LastName,
            Email = requestBody.Email,
            Role = "User"
        };
        
        _dbContext.Users.Add(user);
        _dbContext.SaveChanges();
        
        return Ok ("User created");
    }

    [HttpGet("{id}")]
    public IActionResult GetUserDetail(Guid id)
    {
        var query = _dbContext.Users.Where(m => m.IsDeleted == false);
        
        query =  query.Where(m => m.Id == id);

        var selectQuery = 
            query.Select(x => new Response.GetUserDetailResponse()
        {
            Id = x.Id,
            FirstName = x.FirstName,
            LastName = x.LastName,
            Email = x.Email,
            Role =  x.Role,
            JobTitle = x.Mentor.JobTitle,
            Organize =  x.Mentor.Organize,
            Categories = x.Mentor.MentorCategories
                .Select(mc => new Response.CategoryResponse()
                {
                    Id = mc.CategoryId.GetValueOrDefault(),
                    Name = mc.Category.Name,
                }).ToList()
        });
        var result = selectQuery.FirstOrDefault();
        return Ok(result);
    }
}
