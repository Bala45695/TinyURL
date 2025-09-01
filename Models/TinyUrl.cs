using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YourApp.Models
{
    [Table("tiny_urls")]
    public class TinyUrl
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required, MaxLength(20)]
        [Column("short_code")]
        public string ShortCode { get; set; } = string.Empty;

        [Required, MaxLength(2048)]
        [Column("original_url")]
        public string OriginalUrl { get; set; } = string.Empty;

        [Column("is_private")]
        public bool IsPrivate { get; set; }

        [Column("click_count")]
        public long ClickCount { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("expires_at")]
        public DateTime? ExpiresAt { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;
    }
}
