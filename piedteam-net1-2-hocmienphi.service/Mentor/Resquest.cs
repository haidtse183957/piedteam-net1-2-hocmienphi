namespace piedteam_net1_2_hocmienphi.service.Mentor;

public class Resquest
{
    public class CreateRequestMentor : User.Resquest.CreateUserResquest
    {
        public string JobTitle  { get; set; }
        public string Organize { get; set; }
        public List<Guid> Categories { get; set; }
    }
    
}