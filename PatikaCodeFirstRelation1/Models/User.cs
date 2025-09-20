using Microsoft.Extensions.Hosting;
using System.ComponentModel.DataAnnotations;

namespace PatikaApi.Models;

public class User
{
    public int Id { get; set; }

    [Required, StringLength(40)]
    public string Username { get; set; } = null!;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = null!;

    public ICollection<Post> Posts { get; set; } = new List<Post>();
}
