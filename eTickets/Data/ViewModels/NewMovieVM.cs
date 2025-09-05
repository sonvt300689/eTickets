using eTickets.Data;
using eTickets.Data.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace eTickets.Models
{
    public class NewMovieVM
    {
        public int Id { get; set; }

        [Display(Name = "Tên phim")]
        [Required(ErrorMessage = "Vui lòng nhập tên")]
        public string Name { get; set; }

        [Display(Name = "Mô tả")]
        [Required(ErrorMessage = "Vui lòng nhập mô tả")]
        public string Description { get; set; }

        [Display(Name = "Giá")]
        [Required(ErrorMessage = "Vui lòng nhập giá")]
        public double Price { get; set; }

        [Display(Name = "URL ảnh poster")]
        [Required(ErrorMessage = "Vui lòng nhập URL")]
        public string ImageURL { get; set; }

        [Display(Name = "Ngày bắt đầu")]
        [Required(ErrorMessage = "Bắt buộc")]
        public DateTime StartDate { get; set; }

        [Display(Name = "Ngày kết thúc")]
        [Required(ErrorMessage = "Bắt buộc")]
        public DateTime EndDate { get; set; }

        [Display(Name = "Thể loại")]
        [Required(ErrorMessage = "Bắt buộc")]
        public MovieCategory MovieCategory { get; set; }

        //Relationships
        [Display(Name = "Chọn nhân vật")]
        [Required(ErrorMessage = "Bắt buộc")]
        public List<int> ActorIds { get; set; }

        [Display(Name = "Chọn rạp phim")]
        [Required(ErrorMessage = "Bắt buộc")]
        public int CinemaId { get; set; }

        [Display(Name = "Nhà sản xuất")]
        [Required(ErrorMessage = "Bắt buộc")]
        public int ProducerId { get; set; }
    }
}
