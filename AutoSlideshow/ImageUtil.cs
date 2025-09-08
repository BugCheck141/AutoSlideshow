using System.Drawing;

class ImageUtil {
	/// <summary>
	/// Calculates a confidence score for whether an image is suitable for daytime display.
	/// </summary>
	/// <param name="imagePath"></param>
	/// <returns>confidence (0-1)</returns>
	public static double CalculateDaytimeConfidence(string imagePath) {
		Bitmap bmp;
		try {
			bmp = new Bitmap(imagePath);
		}
		catch (Exception ex) {
			Console.WriteLine($"Error loading image {imagePath}: {ex.Message}");
			return 0; // Return 0 confidence if image cannot be loaded
		}
		int width = bmp.Width;
		int height = bmp.Height;

		double[] luminances = new double[width * height];
		double[] saturations = new double[width * height];
		double totalLuminance = 0;
		double totalSaturation = 0;
		int index = 0;

		for (int y = 0; y < height; y++) {
			for (int x = 0; x < width; x++) {
				Color pixel = bmp.GetPixel(x, y);

				// Convert RGB to grayscale brightness (luminance)
				double brightness = 0.45 * pixel.R + 0.35 * pixel.G + 0.2 * pixel.B;
				luminances[index] = brightness;
				totalLuminance += brightness;

				// Approximate saturation from RGB (not true HSV)
				double max = Math.Max(pixel.R, Math.Max(pixel.G, pixel.B)) / 255.0;
				double min = Math.Min(pixel.R, Math.Min(pixel.G, pixel.B)) / 255.0;
				double saturation = (max == 0) ? 0 : (max - min) / max;
				saturations[index] = saturation;
				totalSaturation += saturation;

				index++;
			}
		}

		Array.Sort(luminances); // Sort luminances for quartile calculation
		double avgBrightness = totalLuminance / luminances.Length;
		double lowerQuartileBrightness = luminances[luminances.Length / 4];
		double upperQuartileBrightness = luminances[(int)(luminances.Length * 0.75)];
		Array.Sort(saturations);
		double avgSaturation = totalSaturation / saturations.Length;
		double lowerQuartileSaturation = saturations[saturations.Length / 4];
		double upperQuartileSaturation = saturations[(int)(saturations.Length * 0.8)];


		// Compute contrast (standard deviation of brightness)
		double sumSqDiff = 0;
		foreach (double lum in luminances) {
			sumSqDiff += (lum - avgBrightness) * (lum - avgBrightness);
		}
		double contrast = Math.Sqrt(sumSqDiff / luminances.Length);


		// Normalize brightness and saturation to [0,1] (assuming 0-255 for brightness)
		double brightnessNorm = Math.Clamp((avgBrightness * 0.4 + upperQuartileBrightness * 0.6 - 50) / (150 - 50), 0, 1);
		double saturationNorm = Math.Clamp((avgSaturation * 0.4 + upperQuartileSaturation * 0.6 - 0.25) / (0.85 - 0.25), 0, 1);

		// Combine for confidence (weighted average)
		double confidence = 0.6 * brightnessNorm + 0.4 * saturationNorm;

		// Optionally, reduce confidence if contrast is very low (flat/dark image)
		if (contrast < 55 && avgBrightness < 100)
			confidence *= contrast / 55;

		return confidence;
	}

	public static List<string> GetImageFiles(string folder) {
		var supported = new[] { ".jpg", ".jpeg", ".png", ".bmp" };
		return Directory.GetFiles(folder, "*.*", SearchOption.AllDirectories)
										.Where(f => supported.Contains(Path.GetExtension(f).ToLower()))
										.Order()
										.ToList();
	}
}
