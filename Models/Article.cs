using System;
using System.Collections.Generic;

namespace Mln111.Models;

public partial class Article
{
    public Article()
    {
        Comments = new HashSet<Comment>();
    }

    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Slug { get; set; }

    public string? Summary { get; set; }

    public string? Content { get; set; }

    public string? ImageUrl { get; set; }

    public string? AuthorName { get; set; }

    public string? Translator { get; set; }

    public string? Publisher { get; set; }

    public int? PublishYear { get; set; }

    public int? PageCount { get; set; }

    public DateTime? CreatedDate { get; set; }

    public bool? IsPublished { get; set; }

    public int? ViewCount { get; set; }

    public int? CategoryId { get; set; }

    public int? CreatedBy { get; set; }

    public virtual Category? Category { get; set; }

    public virtual Account? CreatedByNavigation { get; set; }

    public virtual ICollection<Comment> Comments { get; set; }
}
