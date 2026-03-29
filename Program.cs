// See https://aka.ms/new-console-template for more information


using TP_MODUL5_103022400074;
    // Class HaloGeneric dari branch generic-method
    public class HaloGeneric
    {
        public void SapaUser<T>(T nama)
        {
            Console.WriteLine("Halo user " + nama);
        }
    }

    // Class DataGeneric dari branch generic-class
    public class DataGeneric<T>
    {
        private T data;

        public DataGeneric(T data)
        {
            this.data = data;
        }

        public void PrintData()
        {
            Console.WriteLine("Data yang tersimpan adalah: " + data);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
            HaloGeneric halo = new HaloGeneric();
            halo.SapaUser<string>("Tegar Suanda");

          
            DataGeneric<string> dataGeneric = new DataGeneric<string>("103022400074");
            dataGeneric.PrintData();
        }
    }

