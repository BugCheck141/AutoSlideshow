using System.Globalization;

namespace AutoSlideshow {
	struct DBEntry {
		public String Path;
		public double Confidence;
		public int Order;
	}
	class Scanner {
		public static List<DBEntry> ReadDatabase(string dbPath) {
			var entries = new List<DBEntry>();
			if (!File.Exists(dbPath)) return entries;
			foreach (var line in File.ReadAllLines(dbPath)) {
				var parts = line.Split(',');
				if (parts.Length >= 3) {
					entries.Add(new DBEntry {
						Path = parts[0],
						Confidence = double.Parse(parts[1], CultureInfo.InvariantCulture),
						Order = int.Parse(parts[2])
					});
				}
			}
			entries.Sort((a, b) => a.Order.CompareTo(b.Order));
			return entries;
		}
		public static void Scan(string rootFolder) {
			string dbDir = Path.Combine(rootFolder, ".autoSlideshow");
			Directory.CreateDirectory(dbDir);

			string dbPath = Path.Combine(dbDir, "image_db.csv");
			string statusPath = Path.Combine(dbDir, "status.ini");

			var known = new Dictionary<string, (double, int)>();
			int maxOrder = -1;

			if (File.Exists(dbPath)) {
				foreach (var line in File.ReadAllLines(dbPath)) {
					var parts = line.Split(',');
					if (parts.Length >= 3) {
						string path = parts[0];
						double confidence = double.Parse(parts[1], CultureInfo.InvariantCulture);
						int order = int.Parse(parts[2]);
						known[path] = (confidence, order);
						if (order > maxOrder) maxOrder = order;
					}
				}
			}

			var images = ImageUtil.GetImageFiles(rootFolder);
			var newEntries = new List<string>();
			int newImageCount = 0;
			foreach (var image in images) {
				string relative = Path.GetRelativePath(rootFolder, image);
				// put known images in newEntries with old value, or add new ones, to make sure newEntries contains only existing images
				if (known.ContainsKey(relative)) { 
					var (confidence, order) = known[relative];
					newEntries.Add($"{relative},{confidence.ToString(CultureInfo.InvariantCulture)},{order}");
				}
				else { 
					double confidence = ImageUtil.CalculateDaytimeConfidence(image);
					int newOrder = ++maxOrder;
					newEntries.Add($"{relative},{confidence.ToString(CultureInfo.InvariantCulture)},{newOrder}");
					newImageCount++;
					Console.WriteLine($"New image found: {relative} (Confidence: {confidence}, Order: {newOrder})");
				}
			}

			File.WriteAllLines(dbPath, newEntries);
			Console.WriteLine($"Scan complete. {newImageCount} new images added, {newEntries.Count} total images");
		}

		public static void Shuffle(string rootFolder) {
			string dbDir = Path.Combine(rootFolder, ".autoSlideshow");
			string dbPath = Path.Combine(dbDir, "image_db.csv");

			if (!File.Exists(dbPath)) {
				Console.WriteLine("No image database found. Run 'scan' first.");
				return;
			}

			// Read all entries
			var entries = ReadDatabase(dbPath);

			// Create new randomized order
			var random = new Random();
			var shuffledEntries = entries.OrderBy(x => random.Next()).ToList();

			// Write back with new order values
			var newLines = shuffledEntries.Select((entry, index) => 
				$"{entry.Path},{entry.Confidence.ToString(CultureInfo.InvariantCulture)},{index}");
			
			File.WriteAllLines(dbPath, newLines);
			Console.WriteLine($"Database shuffled. {entries.Count} entries reordered.");
		}
	}
}
