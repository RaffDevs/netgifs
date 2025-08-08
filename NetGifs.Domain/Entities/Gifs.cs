using System;
using System.ComponentModel.DataAnnotations;

namespace NetGifs.Domain.Entities;

public class Gifs
{
    [Key]
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public Guid UserId { get; set; }
}
