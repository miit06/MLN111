using System;

namespace Mln111.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int ArticleId { get; set; }
        public string AuthorName { get; set; } = null!;
        public string? Email { get; set; }
        public string Content { get; set; } = null!;
        public DateTime? CreatedDate { get; set; }

        public virtual Article Article { get; set; } = null!;
    }
}
