using ImageUploadMVC.Data;
using ImageUploadMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace ImageUploadMVC.Controllers
{
	public class ImageController : Controller
	{
		private readonly ImageDbContext img;
		private readonly IWebHostEnvironment env;
		public ImageController(ImageDbContext img, IWebHostEnvironment env)
		{
			this.img = img;
			this.env = env;
		}
		public IActionResult Index()
		{
			var images = img.Images.ToList();
			return View(images);
		}

		public IActionResult Upload()
		{
			return View();
		}
		[HttpPost]
		public IActionResult Upload(Image image)
		{
			if (image.ImageFile != null)
			{
				string folderPath =
					Path.Combine(
					env.WebRootPath,
					"images"
				);
				if (!Directory.Exists(folderPath))
				{
					Directory.CreateDirectory(folderPath);
				}
		
				string fileName =
					Guid.NewGuid().ToString()
					+ Path.GetExtension(
						image.ImageFile.FileName
					);

				string imagePath =
					Path.Combine(
						env.WebRootPath,
						"images",
						fileName
					);
				

				using (var stream =
					new FileStream(
						imagePath,
						FileMode.Create
					))
				{
					image.ImageFile.CopyTo(stream);
				}

				image.ImagePath = fileName;
			}
			img.Images.Add(image);
			img.SaveChanges();
			return RedirectToAction("Index");
		}
	}
}
