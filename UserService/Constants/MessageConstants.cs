namespace UserService.Constants
{
    public class MessageConstants
    {
        //Error Messages:
        public static readonly string BadRequest409FailedToRegister = "Failed to register user.";
        public static readonly string BadRequest403FailedToLogin = "Invalid username or password.";
        public static readonly string BadRequest401FailedTorefreshtoken = "Invalid member id or refresh token.";


        //Success Messages:
        public static readonly string Success200UserAdded = "User Added!";
    }
}
