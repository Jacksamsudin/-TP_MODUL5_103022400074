using System;
using System.Collections.Generic;
using System.Text;

namespace TP_MODUL5_103022400074
{
    public class HaloGeneric
    {
        public void SapaUser<T>(T nama)
        {
            Console.WriteLine("Halo user " + nama);
        }
    }
}
