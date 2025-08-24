using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LottoSimulation
{
    internal class RandomUtils
    {
        // 랜덤으로 1~45 의 숫자를 중복없이 뽑는거
        public static int GetRandomNumberNoDuplicate(HashSet<int> duplicateSet) 
        {
            if (duplicateSet.Count >= 45)
                throw new InvalidOperationException("더 이상 뽑을 수 있는 숫자가 없습니다. 프로그램 오류");

            int rnd = Random.Shared.Next(1, 46);
            
            if (duplicateSet.Contains(rnd))
                return GetRandomNumberNoDuplicate(duplicateSet);

            return rnd;
        }
    }
}
