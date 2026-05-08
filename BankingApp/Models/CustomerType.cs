using System;
using System.Collections.Generic;

namespace BankingApp.Models;

public partial class CustomerType
{
    public int CustomerTypeId { get; set; }

    public string TypeName { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
}
