using Microsoft.AspNetCore.Mvc;
using piedteam_net1_2_hocmienphi.repository;
using piedteam_net1_2_hocmienphi.repository.entity;
using piedteam_net1_2_hocmienphi.service.Category;

namespace piedteam_net1_2_hocmienphi.api.Controller;

[ApiController]
[Route("[controller]")]

public class MentorController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    
    public MentorController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    [HttpPost]
    public IActionResult CreateMarket(Resquest.CreateMentor requestBody)
    {
        var newMarket = new Mentor()
        {
            Id = Guid.NewGuid(),
            FirstName = requestBody.FirstName,
            LastName = requestBody.LastName,
            Email = requestBody.Email,
        };
        return Ok ();
    }
    
}