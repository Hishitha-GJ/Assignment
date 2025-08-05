using System;
using System.Collections.Generic;

namespace DBFirstConsoleAssignment.Models;

public partial class Flower
{
    public int FlowerId { get; set; }

    public string Name { get; set; } = null!;

    public string? Color { get; set; }

    public decimal? Price { get; set; }

    public bool? Availability { get; set; }
}
