namespace Skill_Link__Final_Project_.Helper.Responses
{
    public class LoginResponse
    {
        public string Token { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public bool HasSpecialization { get; set; }
    }
}
