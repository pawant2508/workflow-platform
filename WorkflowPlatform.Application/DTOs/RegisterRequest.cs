using System;
using System.Collections.Generic;
using System.Text;

namespace WorkflowPlatform.Application.DTOs
{
    public record RegisterRequest(
    string Name,
    string Email,
    string Password
    );
}
