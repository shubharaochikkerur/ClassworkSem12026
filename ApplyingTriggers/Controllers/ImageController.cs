using Microsoft.AspNetCore.Mvc;
using SkiaSharp;
using System.IO;

namespace ApplyingTriggers.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImageController : ControllerBase
    {
        [HttpGet("drawmytext")]
        public IActionResult DrawMyText([FromQuery] string text)
        {
            const int width = 400;
            const int height = 100;

            // 1. Create a bitmap canvas surface
            using var bitmap = new SKBitmap(width, height);
            using var canvas = new SKCanvas(bitmap);

            // 2. Clear the canvas with a background color
            canvas.Clear(SKColors.Beige);

            using var typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.BoldItalic); //font family
            using var font = new SKFont(typeface, 24); //font size
                                                       // 3. Define styling using SKPaint 
                                                       //(acting as our brush, color, and font style)
            using var paint = new SKPaint
            {
                Color = SKColors.DarkBlue,
                IsAntialias = true
            };

            // 4. Draw the text string at coordinates (X, Y)
            canvas.DrawText(text, 10, 50, SKTextAlign.Left, font, paint);

            // 5. Encode the canvas bitmap into a standard PNG byte stream
            using var image = SKImage.FromBitmap(bitmap);
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);
            using var ms = new MemoryStream();

            data.SaveTo(ms);
            return File(ms.ToArray(), "image/png");
        }//end of DrawMyText method

        [HttpGet("drawmeacircle")]
        public IActionResult DrawMeACircle([FromQuery] string text, [FromQuery] int diameter)
        {
            const int width = 400;
            const int height = 200;

            using var bitmap = new SKBitmap(width, height);
            using var canvas = new SKCanvas(bitmap);

            // 1. Background
            canvas.Clear(SKColors.LightYellow);

            // 2. Define the Paint configuration for the circle
            using var circlePaint = new SKPaint
            {
                Color = SKColors.Crimson,
                IsAntialias = true,

                // Change this to SKPaintStyle.Stroke 
                // if you want an outline instead of a filled circle!
                Style = SKPaintStyle.Fill,
                StrokeWidth = 5 // Only applies if Style is Stroke or StrokeAndFill
            };

            // 3. Draw the circle
            // Parameters: CenterX, CenterY, Radius, Paint
            float centerX = width / 2f;  // 200
            float centerY = height / 2f; // 100
            float radius = diameter / 2;

            canvas.DrawCircle(centerX, centerY, radius, circlePaint);

            // 4. (Optional) Keep your text on top of it if you're layering shapes!
            using var typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.BoldItalic);
            using var font = new SKFont(typeface, 18);
            using var textPaint = new SKPaint
            {
                Color = SKColors.White,
                IsAntialias = true
            };

            //// Center the text slightly to sit inside the circle
            canvas.DrawText(text ?? "Hi", centerX - 30, centerY + 6, SKTextAlign.Left, font, textPaint);

            // 5. Encode and return
            using var image = SKImage.FromBitmap(bitmap);
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);
            using var ms = new MemoryStream();

            data.SaveTo(ms);

            return File(ms.ToArray(), "image/png");
        }
    }
}
