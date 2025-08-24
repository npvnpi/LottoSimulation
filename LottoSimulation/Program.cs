using System.Reflection.Metadata;

namespace LottoSimulation
{
    internal class Program
    {
        static string MaskLottoNumber(int num) 
        {
            if (num == 0) return "_";
            else return num.ToString();
        }

        static async Task Main(string[] args)
        {
            int[] lotto = new int[6];
            Console.WriteLine("로또 시뮬레이션 프로그램 v1");
            Console.WriteLine("로또 번호를 입력해주세요.");

            while (true)
            {
                // 초기화 작업
                HashSet<int> duplicateLottoSet = new HashSet<int>();

                for (int i = 0; i < 6; i++)
                    lotto[i] = 0;

                for (int i = 0; i < 6; i++)
                {
                    Console.WriteLine($"당신의 로또 번호: " +
                        $"{MaskLottoNumber(lotto[0])}, " +
                        $"{MaskLottoNumber(lotto[1])}, " +
                        $"{MaskLottoNumber(lotto[2])}, " +
                        $"{MaskLottoNumber(lotto[3])}, " +
                        $"{MaskLottoNumber(lotto[4])}, " +
                        $"{MaskLottoNumber(lotto[5])}");

                    Console.WriteLine($"{i+1}번째 번호를 입력해주세요.");
                    if (int.TryParse(Console.ReadLine(), out int userSelectNumber))
                    {
                        if (userSelectNumber <= 0 || userSelectNumber > 45)
                        {
                            Console.WriteLine("로또 범위의 숫자는 1부터 45까지 입니다. 다시 입력해주세요");
                            i--;
                            continue;
                        }

                        if (duplicateLottoSet.Contains(userSelectNumber))
                        {
                            Console.WriteLine("이미 선택한 숫자 입니다. 다시 입력해주세요");
                            i--;
                            continue;
                        }

                        duplicateLottoSet.Add(userSelectNumber);
                        lotto[i] = userSelectNumber;
                    }
                    else
                    {
                        Console.WriteLine("숫자가 아닌 걸 입력했어요! 다시입력해주세요.");
                        i--;
                        continue;
                    }
                }

                Console.Clear();

                Console.WriteLine($"당신의 최종 로또 번호: " +
                                    $"{MaskLottoNumber(lotto[0])}, " +
                                    $"{MaskLottoNumber(lotto[1])}, " +
                                    $"{MaskLottoNumber(lotto[2])}, " +
                                    $"{MaskLottoNumber(lotto[3])}, " +
                                    $"{MaskLottoNumber(lotto[4])}, " +
                                    $"{MaskLottoNumber(lotto[5])}");

                Console.WriteLine("이대로 확정하고 정말로 진행하시겠습니까? Y:예, N:다시 선택");
                string? CheckYn = Console.ReadLine();
                if (string.IsNullOrEmpty(CheckYn))
                {
                    Console.WriteLine("입력이 비었거나 null입니다. 기본값 N으로 처리합니다.");
                    CheckYn = "N";
                }

                while (CheckYn.ToUpper() != "Y" && CheckYn.ToUpper() != "N")
                {
                    Console.WriteLine("Y(예) 또는 N(아니오)를 입력해주세요. 다시 입력해주세요");
                    CheckYn = Console.ReadLine();
                    if (string.IsNullOrEmpty(CheckYn))
                    {
                        Console.WriteLine("입력이 비었거나 null입니다. 기본값 N으로 처리합니다.");
                        CheckYn = "N";
                    }
                }

                if (CheckYn.ToUpper() == "Y")
                    break;
            }
            int simulationNumber;
            while (true)
            {
                Console.WriteLine("시뮬레이션 방법: 1.회차 지정, 2.당첨될때까지 무한");
                string simulationType = Console.ReadLine();
                while (int.TryParse(simulationType, out simulationNumber) == false)
                {
                    Console.WriteLine("숫자를 입력해주세요. 다시 입력해주세요.");
                    simulationType = Console.ReadLine();
                }

                if (simulationNumber != 1 && simulationNumber != 2)
                {
                    Console.WriteLine("1(회차 지정)또는 2(당첨 될때까지 무한)를 입력해주세요. 다시 입력해주세요");
                    continue;
                }
                else
                {
                    break;
                }
            }

            long TypeStage = -1; // -1은 당첨될때까지 무한으로 돌림

            // 회차 지정
            if (simulationNumber == 1)
            {
                Console.WriteLine("몇 회차까지 돌릴지 지정해주세요. ex) 1000번 > 1000 입력");
                string typeStage = Console.ReadLine();
                while (long.TryParse(typeStage, out TypeStage) == false)
                {
                    Console.WriteLine("숫자를 입력해주세요. 다시 입력해주세요.");
                    typeStage = Console.ReadLine();
                }
            }

            Console.Clear();

            Console.WriteLine($"당신의 최종 로또 번호: " +
                    $"{MaskLottoNumber(lotto[0])}, " +
                    $"{MaskLottoNumber(lotto[1])}, " +
                    $"{MaskLottoNumber(lotto[2])}, " +
                    $"{MaskLottoNumber(lotto[3])}, " +
                    $"{MaskLottoNumber(lotto[4])}, " +
                    $"{MaskLottoNumber(lotto[5])}");

            if (TypeStage == -1)
            {
                Console.WriteLine("당첨 될떄까지 시뮬레이션을 돌립니다.");
            }
            else
            {
                Console.WriteLine($"{TypeStage}번 만큼 시뮬레이션을 돌립니다.");
            }

            Console.Clear();

            LottoApp app = new LottoApp(TypeStage, lotto);
            await app.RunAsync();
        }
    }
}
