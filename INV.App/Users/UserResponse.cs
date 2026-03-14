using System;
using System.Collections.Generic;
using System.Text;

namespace INV.App.Users;

public class UserResponse
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
