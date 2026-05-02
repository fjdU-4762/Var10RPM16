using System;
using System.Collections.Generic;

namespace WarehouseRPM16.Models;

public partial class Supply
{
    public int Id { get; set; }

    public string SupplierNumber { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string SupplierCity { get; set; } = null!;

    public string PartName { get; set; } = null!;

    public string PartColor { get; set; } = null!;

    public decimal PartWeight { get; set; }

    public string StorageCity { get; set; } = null!;
}
