namespace Service.Identity.DTOs.User
{
    public record AuthorizeResponse(string Token, UserInforResponse UserInfo, bool IsSuccess = true);
}
