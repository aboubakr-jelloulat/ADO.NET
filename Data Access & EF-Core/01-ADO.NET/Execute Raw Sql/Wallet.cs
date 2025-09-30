namespace _01_ADO.NET.Execute_Raw_Sql
{
    public class Wallet
    {
        public int Id { get; set; }

        public string Holder { get; set; }

        public decimal ? Balance { get; set; }


        public override string ToString()
        {
            return $"[{this.Id}] {this.Holder}  ({this.Balance:C})";
        }


    }
}
