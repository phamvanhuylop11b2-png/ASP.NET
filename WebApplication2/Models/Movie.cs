using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tiêu đề phim không được để trống")]
        [StringLength(150)]
        [Display(Name = "Title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ngày phát hành không được để trống")]
        [DataType(DataType.Date)]
        [Display(Name = "Date")]
        public DateTime ReleaseDate { get; set; }

        [Required(ErrorMessage = "Thời lượng phim không được để trống")]
        [Range(1, 1000, ErrorMessage = "Thời lượng phải lớn hơn 0")]
        [Display(Name = "Duration")]
        public int Duration { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thể loại")]
        [Display(Name = "Genre")]
        public int GenreId { get; set; }

        [ForeignKey("GenreId")]
        public Genre? Genre { get; set; }
    }
}

