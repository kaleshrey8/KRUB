using System;
using System.Collections.Generic;

namespace BankingApp.Models;

public partial class AccountType
{
    public int AccountTypeId { get; set; }

    public string TypeName { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }
}
