using System;
using System.Collections.Generic;
using System.Text;

namespace WorkflowPlatform.Application.DTOs
{
    public record LoginRequest(
        string Email,
        string Password
    );
}
