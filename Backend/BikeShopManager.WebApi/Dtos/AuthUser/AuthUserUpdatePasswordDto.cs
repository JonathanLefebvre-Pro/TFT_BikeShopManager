namespace BikeShopManager.WebApi.Dtos;

public class AuthUserUpdatePasswordDto
{
    public required string OldPassword { get; set; }

    public required string NewPassword { get; set; }
}
