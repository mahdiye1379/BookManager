using BookManager.Domain.Model.Books;
using BookManager.Domain.Model.Podcasts;
using BookManager.Domain.Model.Users;

namespace BookManager.Domain.Model
{
    public class Comment
    {
        public Guid Id { get; set; }
        public string Text { get; set; }
        public Guid UserId { get; set; }
        public Guid? ParentCommentID { get; set; }
        public Comment? ParentComment { get; set; }
        public ICollection<Comment>? Replies { get; set; } = new List<Comment>();

        public Guid BookId { get; set; }
        public Book? book { get; set; }

        public Guid PodCastId { get; set; }
        public Podcast? Podcast { get; set; }

    }
}
