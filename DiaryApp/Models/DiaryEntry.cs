using System.ComponentModel.DataAnnotations;

namespace DiaryApp.Models
{
    public class DiaryEntry
    {
        //[Key] //Not required for Id
        public int Id { get; set; }
        [Required] // Title required
        // [Required(ErrorMessage = "Please enter a diary entry title!")]
        // [StringLength(100,MinimumLength = 3,
        //    ErrorMessage = "Title must be between 3 and 100 characters long!")] // Not required as back-end
        //    validation in DiaryEntriesController.cs
        public string Title { get; set; } = string.Empty;
        [Required] // Content required
        public string Content { get; set; } = string.Empty;
        [Required] // Date & time required
        public DateTime Created { get; set; } = DateTime.Now;
    }
}
