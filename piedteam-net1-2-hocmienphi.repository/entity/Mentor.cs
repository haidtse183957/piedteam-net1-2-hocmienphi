using piedteam_net1_2_hocmienphi.repository.abstraction;

namespace piedteam_net1_2_hocmienphi.repository.entity;

public class Mentor : BaseEntity<Guid>
{
    public string JobTitle  { get; set; }
    public string Organize { get; set; }
    
    
    
    public ICollection<User> Users { get; set; }
    
}