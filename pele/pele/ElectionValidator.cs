using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace pele
{
    public static class ElectionValidator
    {
        private const string StartsWithRank = @"^\d+";
        private const string RankThenDash = @"^\d+-";

        public static bool IsRanked(string fileName)
        {
            return Regex.IsMatch(fileName, StartsWithRank);
        }

        // Ranks are assigned from the top down, so with n files and r of them ranked,
        // the ranked files should hold ranks n - r + 1 through n, each exactly once.
        public static List<string> Validate(IEnumerable<string> fileNames)
        {
            var allFileList = fileNames.ToList();
            var totalFileCount = allFileList.Count;
            var rankedFiles = allFileList.Where(IsRanked).ToList();
            var minExpectedRank = totalFileCount - rankedFiles.Count + 1;

            var errList = new List<string>();
            var seenRanks = new HashSet<int>();
            foreach (var fileName in rankedFiles)
            {
                if (!Regex.IsMatch(fileName, RankThenDash))
                {
                    errList.Add($"Missing '-' between rank and subject in {fileName}.");
                }

                var r = Regex.Match(fileName, StartsWithRank).Value;
                if (!int.TryParse(r, out var rank) || rank < minExpectedRank || rank > totalFileCount)
                {
                    errList.Add($"Unexpected rank {r}.");
                }
                else if (!seenRanks.Add(rank))
                {
                    errList.Add($"Duplicate rank {rank}.");
                }
            }

            return errList;
        }
    }
}
