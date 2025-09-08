namespace AutoSlideshow {
	class Updater {
		public static int Update(string rootFolder) {
			string dbDir = Path.Combine(rootFolder, ".autoSlideshow");
			string dbPath = Path.Combine(dbDir, "image_db.csv");
			string statusPath = Path.Combine(dbDir, "status.ini");

			if (!File.Exists(dbPath)) return -1;

			var db = Scanner.ReadDatabase(dbPath);

			bool isDaytime = DateTime.Now.Hour >= 3 && DateTime.Now.Hour < 15;

			string? lastDaytimeImagePath = null;
			string? lastNighttimeImagePath = null;
			if (File.Exists(statusPath)) {
				var lines = File.ReadAllLines(statusPath);
				foreach (var line in lines) {
					if (line.StartsWith("last_daytime_image_path="))
						lastDaytimeImagePath = line["last_daytime_image_path=".Length..];
					else if (line.StartsWith("last_nighttime_image_path="))
						lastNighttimeImagePath = line["last_nighttime_image_path=".Length..];
				}
			}
			string? lastImagePath = isDaytime ? lastDaytimeImagePath : lastNighttimeImagePath;

			var candidates = db.Where(e => isDaytime ? e.Confidence > 0.5 : e.Confidence <= 0.5)
												 .OrderBy(e => e.Order).ToList();
			if (candidates.Count == 0) {
				Console.WriteLine("No suitable images found for the current time of day.");
				return -2;
			}

			int currentIndex = candidates.FindIndex(e => e.Path == lastImagePath);
			if (currentIndex >= candidates.Count - 1) {
				// If the last image is not found or reached the end, shuffle the candidates
				Console.WriteLine("Last image not found or reached the end of the list, shuffling candidates.");
				Scanner.Shuffle(rootFolder);
				return -3;
			}
			int nextIndex = (currentIndex + 1) % candidates.Count;
						var nextImage = candidates[nextIndex];
			string fullPath = Path.Combine(rootFolder, nextImage.Path);
			if (!File.Exists(fullPath)) {
				Console.WriteLine($"Image file not found: {candidates[nextIndex].Path}, rebuild database");
				// rebuild database
				File.Delete(dbPath);
				return -4;
			}
			SetWallpaper(fullPath);

			// Update status
			if (isDaytime)
				lastDaytimeImagePath = nextImage.Path;
			else
				lastNighttimeImagePath = nextImage.Path;
			var status = new List<string>
			{
				$"last_runtime={DateTime.Now}",
				$"last_daytime_image_path={lastDaytimeImagePath}",
				$"last_nighttime_image_path={lastNighttimeImagePath}"
			};
			File.WriteAllLines(statusPath, status);

			Console.WriteLine($"Wallpaper updated to: {nextImage.Path},{nextImage.Confidence},{nextImage.Order}");
			return 0;
		}

		// WinAPI call
		[System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
		private static extern bool SystemParametersInfo(int uAction, int uParam, string lpvParam, int fuWinIni);
		private const int SPI_SETDESKWALLPAPER = 0x14;
		private const int SPIF_UPDATEINIFILE = 0x01;
		private const int SPIF_SENDCHANGE = 0x02;

		public static void SetWallpaper(string path) {
			SystemParametersInfo(SPI_SETDESKWALLPAPER, 0, path, SPIF_UPDATEINIFILE | SPIF_SENDCHANGE);
		}
	}
}

