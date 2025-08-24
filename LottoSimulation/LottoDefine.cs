using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LottoSimulation
{
    public static class LottoDefine 
    {
        public enum LottoRank
        {
            None = 0, // 꽝
            Fifth = 5,
            Fourth = 4,
            Third = 3,
            Second = 2,
            First = 1
        }

        public static readonly Dictionary<LottoRank, long> Prize = new()
    {
        { LottoRank.First, 2_500_000_000 },  // 1등 (예시 평균치)
        { LottoRank.Second, 50_000_000 },    // 2등
        { LottoRank.Third, 1_500_000 },      // 3등
        { LottoRank.Fourth, 50_000 },        // 4등 (고정)
        { LottoRank.Fifth, 5_000 },          // 5등 (고정)
        { LottoRank.None, 0 }                // 꽝
    };
    }
}
