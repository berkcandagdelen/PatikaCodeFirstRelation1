using System.ComponentModel.DataAnnotations;

namespace PatikaApi.Models;

public class Post
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = null!;

    [Required]
    public string Content { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
