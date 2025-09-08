
namespace AutoSlideshow {
	class Program {
		static void Main(string[] args) {
			if (args.Length != 2) {
				Console.WriteLine("Usage: autoSlideshow scan <folder> OR update <folder> OR shuffle");
				return;
			}

			string command = args[0];
			string folder = args[1];

			if (command == "scan")
				Scanner.Scan(folder);
			else if (command == "update") {
				Scanner.Scan(folder);
				int ret = Updater.Update(folder);
				Console.WriteLine("Update() ret = " + ret);
				if (ret == -3 || ret == -4) {
					Scanner.Scan(folder);
					Updater.Update(folder);
				}
			}
			else if (command == "shuffle") {
				Scanner.Shuffle(folder);
			}
			else
				Console.WriteLine("Unknown command.");
		}
	}
}