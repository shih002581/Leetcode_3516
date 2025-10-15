namespace Leetcode3516
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("輸入x");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("輸入y");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine("輸入z");
            int c = int.Parse(Console.ReadLine());

            Console.WriteLine("答案:");
            Console.WriteLine(FindClosest(a,b,c));

            //回傳值 int 1 or 2 or 0 輸入 x y z
            int FindClosest(int x, int y, int z)
        {
                //1.輸入
                //先算x與y到z的距離
                int dx = x - z;
                int dy = y - z;

                //2.處理
                //距離的絕對值
                if (dx < 0) dx = -dx;
                if (dy < 0) dy = -dy;

                //3.輸出
                if (dx < dy)
                {
                  return 1;
                }
                  else if (dx > dy)
                {
                  return 2;
                }
                  else
                {
                  return 0;
                }
        }
    }
}
    }
