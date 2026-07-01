namespace piedteam_net1_2_hocmienphi.service.User;

public class Resquest
{
    public class CreateUserResquest 
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        
        public string Role { get; set; }
    }
    
}