using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.DTOs.Comment
{
    public class CommentDto
    {
        public int Id { get; set; }
        public string CommentText { get; set; }
        public string UserId { get; set; }
        public string UserImg { get; set; }
        public string UserFullName { get; set; }
        public string CreatedDate { get; set; }
        public int LikeCount { get; set; }
        public bool IsLiked { get; set; }
        public bool IsMine { get; set; }
        public int PostId { get; set; }
        public bool IsHidden { get; set; }
        public bool IsPostOwner { get; set; }
    }
}
