using eTickets.Data.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace eTickets.Models
{
    public class Actor:IEntityBase
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Ảnh")]
        [Required(ErrorMessage = "Bắt buộc")]
        public string ProfilePictureURL { get; set; }

        [Display(Name = "Tên diễn viên")]
        [Required(ErrorMessage = "Bắt buộc")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Tên phải từ 3 đến 50 kí tự")]
        public string FullName { get; set; }

        [Display(Name = "Tiểu sử")]
        [Required(ErrorMessage = "Bắt buộc")]
        public string Bio { get; set; }

        //Relationships
        public List<Actor_Movie> Actors_Movies { get; set; }
    }
}
