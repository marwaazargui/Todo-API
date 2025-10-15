using System;
using System.Collections.Generic;

namespace RedMarCore.Models;

public partial class Task
{
    public virtual int Id { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }
    public virtual string? Image { get; set; }
    public virtual string Status { get; set; } = null!;
    public virtual string UserId { get; set; }
    public virtual AspNetUser User { get; set; }
    public bool Enabled { get; set; } = true;
    public DateTime Created { get; set; } = DateTime.UtcNow;


    // Add a public parameterless constructor if not already there
    public Task() { }
}

