using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ApiWithJwt.Models
{
    public class DiaryEntry
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime LastModifiedAt { get; set; }
        public string UserId { get; set; }

        public ApplicationUser User { get; set; }

        public List<DiaryImage>? Images { get; set; }
        public List<HashTag>? HashTags { get; set; }
    }

    public class DiaryImage
    {
        public int Id { get; set; }

        public string ImageUrl { get; set; }

        public int DiaryEntryId { get; set; }

        public DiaryEntry DiaryEntry { get; set; }
    }
    public class HashTag
    {
        public int Id { get; set; }
        public string Tag { get; set; }
        public int DiaryEntryId {  get; set; }
        public DiaryEntry DiaryEntry { get; set; }
    }
    public class DiaryEntryDto
    {
        [Required]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public List<IFormFile>? Images { get; set; }
        public List<string>? HashTags { get; set; }    

    }

    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        public IFormFile ProfileImage { get; set; }
    }

    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }

    public class JwtSettings
    {
        public string Secret { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
    }
}
