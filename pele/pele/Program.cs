using System;
using System.IO;
using System.Linq;
using System.Media;
using System.Reflection;
using System.Text;

namespace pele
{
    class Program
    {
        public static string TargetPath { get; set; }

        public static void Usage()
        {
            Console.WriteLine("Usage: pele <directory-to-watch>");
        }

        public static void PlayChime()
        {
            var player = new SoundPlayer();

            player.SoundLocation = ChimeLocation;
            player.Play();
        }

        public static void ScanElection(object sender, FileSystemEventArgs e)
        {
            Console.WriteLine($"Change in {e.Name}.");

            var di = new DirectoryInfo(TargetPath);
            var fileNames = di.GetFiles("*.jpg").Select(f => f.Name).ToList();
            Console.WriteLine($"{fileNames.Count} files.");

            var rankedFileCount = fileNames.Count(ElectionValidator.IsRanked);
            if (rankedFileCount > 0)
            {
                Console.WriteLine($"{rankedFileCount} ranked files.");

                var errList = ElectionValidator.Validate(fileNames);
                if (errList.Count > 0)
                {
                    PlayChime();
                    errList.ForEach(err => Console.WriteLine(err));
                }
            }
            Console.WriteLine();
        }

        public static string ChimeLocation { get; set;  }

        static void Main(string[] args)
        {
            if(args.Length < 1)
            {
                Usage();
                return;
            }

            var currDirParts = Assembly.GetExecutingAssembly().Location.Split(Path.DirectorySeparatorChar);
            var currDirBuilder = new StringBuilder();
            for(int i = 0; i < currDirParts.Length - 1; i++)
            {
                currDirBuilder.Append(currDirParts[i]);
                currDirBuilder.Append(Path.DirectorySeparatorChar);
            }
            ChimeLocation = Path.Combine(currDirBuilder.ToString(), "chime.wav");

            TargetPath = args[0];
            Console.WriteLine($"Watching {TargetPath}.");
            var watcher = new FileSystemWatcher(TargetPath);
            watcher.Created += ScanElection;
            watcher.Deleted += ScanElection;
            watcher.Renamed += ScanElection;
            watcher.EnableRaisingEvents = true;

            Console.ReadLine();
        }
    }
}
