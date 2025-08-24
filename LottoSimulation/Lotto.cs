using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LottoSimulation
{
    internal class Lotto
    {
        public int[] LottoNumbers { get; } = new int[7];
        public LottoDefine.LottoRank LottoRank { get; set; }
      
        public Lotto() 
        {
            HashSet<int> duplicateHashSet = new HashSet<int>();  
            for (int i = 0; i < 7; i++) 
            {
                int rndNum = RandomUtils.GetRandomNumberNoDuplicate(duplicateHashSet);
                duplicateHashSet.Add(rndNum);
                LottoNumbers[i] = rndNum;
            }
        }

        // 추첨 로직
        public LottoDefine.LottoRank Drawing(int[] userNums)
        {
            if (userNums is null || userNums.Length != 6)
                throw new ArgumentException("userNums must have length 6.");

            bool[] has = new bool[46];
            for (int k = 0; k < 6; k++) has[userNums[k]] = true;

            int matches = 0;
            for (int i = 0; i < 6; i++)
                if (has[LottoNumbers[i]]) matches++;

            int bonus = LottoNumbers[6];
            bool bonusHit = has[bonus];

            if (matches == 6) return LottoDefine.LottoRank.First;
            if (matches == 5 && bonusHit) return LottoDefine.LottoRank.Second;
            if (matches == 5) return LottoDefine.LottoRank.Third;
            if (matches == 4) return LottoDefine.LottoRank.Fourth;
            if (matches == 3) return LottoDefine.LottoRank.Fifth;
            return LottoDefine.LottoRank.None;
        }
    }
}
