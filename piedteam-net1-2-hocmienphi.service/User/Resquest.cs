using piedteam_net1_2_hocmienphi.repository.abstraction;

namespace piedteam_net1_2_hocmienphi.service.User;

public class Resquest : BaseEntity<Guid>
{
    public class ResquestUser()
    {
        public string  FirstName { get; set; }
        public string  LastName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
    }

    public class UpdateUser() : ResquestUser()
    {
        public Guid CategoryId { get; set; }
    }
}