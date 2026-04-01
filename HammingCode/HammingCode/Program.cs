namespace HammingCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // (15,11) Hamming
            // 10001111010
            Console.WriteLine("Enter bit stream");
            string bitstream = Console.ReadLine();

            List<char> msg = bitstream.ToCharArray().ToList();
            List<char> before;
            List<char> error;

            foreach (char c in msg)
            {
                if (c.CompareTo('1') != 0 && c.CompareTo('0') != 0)
                {
                    Console.WriteLine("Faulty input, not 1 or 0");
                    return;
                }
            }
            
            PositionParBits(msg);
            Console.Write($"Parity bits introduced: ");
            PrintCharArr(msg);

            CalculateParityBits(msg);
            Console.Write($"With parity bits calculated: ");
            PrintCharArr(msg);
            before = new List<char>(msg);
            
            IntroduceOneBitError(msg);
            Console.Write($"One Bit error: ");
            PrintCharArr(msg);
            error = new List<char>(msg);

            CheckForError(msg);

            Console.Write($"With parity bits calculated: ");
            PrintCharArr(before);
            Console.Write($"One Bit error:               ");
            PrintCharArr(error);
            Console.Write($"After correction:            ");
            PrintCharArr(msg);
        }

        public static void PrintCharArr(List<char> msg)
        {
            foreach (char c in msg)
            {
                Console.Write($"{c} ");
            }
            Console.WriteLine();
        }

        public static void PositionParBits(List<char> msg)
        {
            for (int p = 1; p < msg.Count; p <<= 1)
            {
                msg.Insert(p - 1, 'A');
            }
        }

        public static void CalculateParityBits(List<char> code)
        {

            for (int p = 1; p < code.Count; p <<= 1)
            {
                int parityCount = 0;
                Console.WriteLine($"\nParity Bit: {p}");
                for (int pos = 1; pos <= code.Count; pos++)
                {
                    if ((pos & p) != 0)
                    {
                        if (pos == p) continue;
                        Console.WriteLine($"Bit: {pos} is used for evaluation");

                        if (code[pos - 1] == '1')
                        {
                            parityCount++;
                        }
                    }
                }

                code[p-1] = (parityCount % 2 == 0) ? '0' : '1';
            }
        }

        public static void IntroduceOneBitError(List<char> code)
        {
            var rnd = new System.Random();
            int rndIdx = rnd.Next(0, code.Count);

            if (code[rndIdx] == '0') code[rndIdx] = '1';
            else code[rndIdx] = '0';
        }

        public static void CheckForError(List<char> code)
        {
            int err = 0b_0000;
            for (int p = 1; p < code.Count; p <<= 1)
            {
                int parityCount = 0;
                Console.WriteLine($"\nParity Bit: {p}");
                for (int pos = 1; pos <= code.Count; pos++)
                {
                    if ((pos & p) != 0)
                    {
                        Console.WriteLine($"Check pos: {pos}");

                        if (code[pos - 1] == '1')
                        {
                            parityCount++;
                        }
                    }
                }

                if (parityCount % 2 == 0)
                {
                    continue;
                }
                else
                {
                    err |= p;
                }
            }
            Console.WriteLine("Error in bit: " + Convert.ToString(err, toBase: 2).PadLeft(4, '0'));

            if (err != 0)
            {
                if (code[err-1] == '0') code[err - 1] = '1';
                else code[err - 1] = '0';
            }
        }

    }
}
