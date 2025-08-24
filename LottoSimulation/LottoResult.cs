using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LottoSimulation
{
    internal sealed record class LottoResult
    {
        public int Rank { get; }
        public int Prize { get; }

        public LottoResult(int rank, int prize)
        {
            Rank = rank;
            Prize = prize;
        }
    }
}
