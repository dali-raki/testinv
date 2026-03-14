using System;
using System.Collections.Generic;
using System.Text;

namespace INV.App.Users;

public class UserInfo
{
    public bool IsAuthenticated { get; set; }
    public string? UserName { get; set; }
    public string? Role { get; set; }

}
