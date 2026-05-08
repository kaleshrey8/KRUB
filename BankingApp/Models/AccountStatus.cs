using System;
using System.Collections.Generic;

namespace BankingApp.Models;

public partial class AccountStatus
{
    public int StatusId { get; set; }

    public string StatusName { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }
}
