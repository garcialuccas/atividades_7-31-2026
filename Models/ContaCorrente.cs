using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace sistema_bancario.Models
{
    public class ContaCorrente : Conta
    {

        private const decimal limite = 200; 

        public ContaCorrente(string t, decimal s) : base(t, s){}

        public override void Sacar(decimal d)
        {
            if ((Saldo - d) < -limite) {Console.WriteLine($"Saldo ficará menor que R$ -{limite}"); return;}
            base.Sacar(d);
        }

        public override void Depositar(decimal d)
        {
            base.Depositar(d);
        }

        public override void Informacoes()
        {
            base.Informacoes();
            Console.WriteLine($"Saldo: R$ {Saldo.ToString("C")}");
        }
    }
}