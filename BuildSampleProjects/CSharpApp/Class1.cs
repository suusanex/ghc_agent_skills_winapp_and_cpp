namespace CSharpApp
{
    public class Class1
    {
        // 2つの整数を乗算する関数
        public int Multiply(int a, int b)
        {
            return a * b;
        }

        // 文字列を大文字に変換する関数
        public string ToUpperCase(string input)
        {
            return input?.ToUpper() ?? string.Empty;
        }
    }
}
