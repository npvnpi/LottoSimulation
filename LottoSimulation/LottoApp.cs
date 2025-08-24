using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LottoSimulation
{

    internal class LottoApp
    {
        // 몇회차를 시도할건가
        public long TryStage { get; set; }
        // 사용자가 선택한 번호 
        public int[] UserSelectNumbers { get; set; } = new int[7];

        private long _trials;
        private long _c1, _c2, _c3, _c4, _c5, _miss;

        private readonly ConcurrentQueue<Lotto> _queue = new();
        private CancellationTokenSource? _cts;
        private Task[]? _producers;

        private int[] _lastWinningNumbers = new int[7];
        private long _lastDrawIndex;

        private int _wonFlag; // 0=아직, 1=당첨 기록됨
        private long _winningTrial;
        private readonly int[] _winningNumbers = new int[7];

        public LottoApp(long TypeStage, int[] UserSelectNumbers) 
        {
            this.TryStage = TypeStage;
            this.UserSelectNumbers = UserSelectNumbers;
        }

        public async Task RunAsync() 
        {
            Console.CursorVisible = false;
            _cts = new CancellationTokenSource();
            StartProducers(Math.Max(2, Environment.ProcessorCount), 100, _cts.Token);


            while (!_cts.IsCancellationRequested) 
            {
                Update(50000);
                Render(false);

                if (TryStage > 0 && Interlocked.Read(ref _trials) >= TryStage) 
                {
                    _cts.Cancel();
                    break;
                }

                await Task.Delay(33); // ~30 FPS
            }

            if (_producers != null) 
                await Task.WhenAll(_producers);

            Console.CursorVisible = true;
            Render(true);
        }

        public void Clear() 
        {
            Console.Clear();
        }

        private void StartProducers(int workers, int batchSize, CancellationToken ct) 
        {
            _producers = new Task[workers];
            for (int w = 0; w < workers; w++)
            {
                _producers[w] = Task.Run(async () => {
                    
                    var rndLocal = new Random();
                    while (!ct.IsCancellationRequested) 
                    {
                        if (TryStage > 0) 
                        {
                            long done = Interlocked.Read(ref _trials);
                            if (done >= TryStage) 
                                break;

                            batchSize = (int)Math.Min(batchSize, TryStage - done);
                        }

                        for (int i = 0; i < batchSize && !ct.IsCancellationRequested; i++) 
                        {
                            var draw = new Lotto();
                            var rank = draw.Drawing(UserSelectNumbers);
                            draw.LottoRank = rank;  
                            _queue.Enqueue(draw);
                        }

                        await Task.Yield();
                    }
                
                }, ct);
            }
        }

        private void Update(int maxConsumePerFrame) 
        {
            int consumed = 0;
            while (consumed < maxConsumePerFrame && _queue.TryDequeue(out var r)) 
            {
                long currentTrial = Interlocked.Increment(ref _trials);
                switch (r.LottoRank)
                {
                    case LottoDefine.LottoRank.First: Interlocked.Increment(ref _c1); break;
                    case LottoDefine.LottoRank.Second: Interlocked.Increment(ref _c2); break;
                    case LottoDefine.LottoRank.Third: Interlocked.Increment(ref _c3); break;
                    case LottoDefine.LottoRank.Fourth: Interlocked.Increment(ref _c4); break;
                    case LottoDefine.LottoRank.Fifth: Interlocked.Increment(ref _c5); break;
                    default: Interlocked.Increment(ref _miss); break;
                }

                if (r.LottoRank == LottoDefine.LottoRank.First)
                {
                    if (Interlocked.CompareExchange(ref _wonFlag, 1, 0) == 0)
                    {
                        _winningTrial = currentTrial;
                        Array.Copy(r.LottoNumbers, _winningNumbers, 7);
                        _cts?.Cancel();
                    }
                    break;
                }

                // 목표 회차 중단
                if (TryStage >= 0 && currentTrial >= TryStage)
                {
                    _lastDrawIndex = currentTrial;
                    Array.Copy(r.LottoNumbers, _lastWinningNumbers, 7);
                    _cts?.Cancel();
                    break;
                }

                if (Volatile.Read(ref _wonFlag) == 0)
                {
                    _lastDrawIndex = currentTrial;
                    Array.Copy(r.LottoNumbers, _lastWinningNumbers, 7);
                }
            }
        }

        private void Render(bool final) 
        {
            Console.SetCursorPosition(0, 0);

            long trials = Interlocked.Read(ref _trials);
            long c1 = Interlocked.Read(ref _c1);
            long c2 = Interlocked.Read(ref _c2);
            long c3 = Interlocked.Read(ref _c3);
            long c4 = Interlocked.Read(ref _c4);
            long c5 = Interlocked.Read(ref _c5);
            long miss = Interlocked.Read(ref _miss);

            bool won = Volatile.Read(ref _wonFlag) == 1;
            long showIndex = won ? _winningTrial : _lastDrawIndex;
            var numbers = won ? _winningNumbers : _lastWinningNumbers;

            var sb = new StringBuilder();
            // Render
            const int Price = 5000;
            long income = LottoDefine.Prize[LottoDefine.LottoRank.First] * c1
                         + LottoDefine.Prize[LottoDefine.LottoRank.Second] * c2
                         + LottoDefine.Prize[LottoDefine.LottoRank.Third] * c3
                         + LottoDefine.Prize[LottoDefine.LottoRank.Fourth] * c4
                         + LottoDefine.Prize[LottoDefine.LottoRank.Fifth] * c5;
            long cost = (long)Price * trials;
            long net = income - cost;

            int width = Math.Max(1, Console.BufferWidth - 1);
            string Pad(string s) => s.Length >= width ? s : s.PadRight(width);

            string elapsed = FormatYearsMonthsDaysFromWeeks(trials);               // 지금까지 경과(주=회차)
            string untilWin = won ? FormatYearsMonthsDaysFromWeeks(_winningTrial)  // 당첨까지 걸린 시간
                                  : "-";                                     // 아직 미당첨이면 대시

            var lines = new[]
            {
                "로또 시뮬레이터 (Async/Task Producer-Consumer)",
                $"회차: {trials:N0}  |  경과: {elapsed}",                 // ← 추가
                won ? $"당첨까지: {untilWin}" : "당첨까지: -",            // ← 추가
                $"내 번호: {string.Join(", ", UserSelectNumbers.Take(6).OrderBy(x=>x))}",
                $"{trials:N0}회차, 당첨번호: {string.Join(", ", numbers.Take(6).OrderBy(x=>x))} | 보너스: {numbers[6]}",
                $"누적 등수 1:{c1:N0}, 2:{c2:N0}, 3:{c3:N0}, 4:{c4:N0}, 5:{c5:N0}, 꽝:{miss:N0}",
                $"지출: {cost:N0}원 | 수입(1~5등): {income:N0}원 | 손익: {net:N0}원",
                new string('-', 60)
            };

            Console.SetCursorPosition(0, 0);
            foreach (var line in lines) Console.WriteLine(Pad(line));
        }

        private static string FormatYearsMonthsDaysFromWeeks(long weeks)
        {
            long daysTotal = weeks * 7;

            long years = daysTotal / 365;
            long remainingDays = daysTotal % 365;

            long months = remainingDays / 30;
            long days = remainingDays % 30;

            return $"{years:N0}년 / {months:N0}월 / {days:N0}일";
        }
    }
}
