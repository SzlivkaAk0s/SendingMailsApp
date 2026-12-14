using System;
using System.Collections.Generic;

namespace SendMailsAPI.Models;

public partial class Email
{
    public Guid Id { get; set; }

    public string? ToEmail { get; set; }

    public string? Subject { get; set; }

    public string? Body { get; set; }

    public DateTime? RegTime { get; set; }
}
