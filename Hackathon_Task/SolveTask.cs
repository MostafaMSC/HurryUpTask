using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hackathon_Task
{
    public class HackathonTask
    {
        public async Task<(List<Gap> missingRanges,
                   Gap longestRange,
                   int totalMissing)> find_missing_ranges(List<int> frames)
        {
            var gaps = new List<Gap>();
            var totalMissing = 0;

            int LargestFrame = GetLargestFrame(frames);
            var frameSet = new HashSet<int>(frames);

            int? gapStart = null;

            for (int i = 1; i <= LargestFrame; i++)
            {
                if (!frameSet.Contains(i))
                {
                    totalMissing++;
                    if (gapStart == null)
                    {
                        gapStart = i;
                    }
                }
                else if (gapStart != null)
                {
                    gaps.Add(new Gap { Start = gapStart.Value, End = i - 1 });
                    gapStart = null;
                }
            }

            if (gapStart != null)
            {
                gaps.Add(new Gap { Start = gapStart.Value, End = LargestFrame });
            }

            var longestGap = GetLongestGap(gaps);

            return (gaps, longestGap, totalMissing);
        }


        public int GetLargestFrame(List<int> frames)
        {
            int Largest = 0;
            foreach (var frame in frames)
            {
                if (frame > Largest)
                {
                    Largest = frame;
                }
            }
            return Largest;
        }

        public Gap GetLongestGap(List<Gap> gaps)
        {
            Gap longest = null;
            int gapSize = 0;

            foreach (var gap in gaps)
            {
                int size = gap.End - gap.Start + 1;
                if (size > gapSize)
                {
                    gapSize = size;
                    longest = gap;
                }
            }

            return longest ?? new Gap { Start = 0, End = 0 };
        }
    }

    public class Gap
    {
        public int Start { get; set; }
        public int End { get; set; }
    }
}
