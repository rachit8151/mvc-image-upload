using System.ComponentModel.DataAnnotations.Schema;

namespace ImageUploadMVC.Models
{
	public class Image
	{
		public int Id { get; set; }
		public string ImagePath { get; set; }

		[NotMapped]
		public IFormFile ImageFile { get; set; }
	}
}
