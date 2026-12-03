namespace Bai_tap_làm_quen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("BÀI TẬP LÀM QUEN");

            int a = NhapSoNguyen("Nhập số nguyên a: ");
            int b = NhapSoNguyen("Nhập số nguyên b: ");
            int c = NhapSoNguyen("Nhập số nguyên c: ");

            int tong = a + b + c;
            long tich = (long)a * b * c;
            double trungBinhCong = (double)tong / 3;
            int max = Math.Max(a, Math.Max(b, c));
            int min = Math.Min(a, Math.Min(b, c));

            Console.WriteLine("Tổng 3 số: {0}", tong);
            Console.WriteLine("Tích 3 số: {0}", tich);
            Console.WriteLine("Trung bình cộng 3 số: {0:F2}", trungBinhCong);
            Console.WriteLine("Giá trị lớn nhất: {0}", max);
            Console.WriteLine("Giá trị nhỏ nhất: {0}", min);
            Console.WriteLine("Nhấn phím bất kỳ để thoát...");
            Console.ReadKey();

            static int NhapSoNguyen(string thongBao)
            {
                int so;
                while (true)
                {
                    Console.Write(thongBao);
                    string? input = Console.ReadLine();
                    if (input != null && int.TryParse(input, out so))
                    {
                        return so;
                    }
                    Console.WriteLine("=> Vui lòng nhập một số nguyên hợp lệ.");
                }
            }
        }
    }
}
