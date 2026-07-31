using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace sistema_bancario.Models
{
    public class ContaPoupanca : Conta
    {
        public ContaPoupanca(string t, decimal s) : base(t, s) { }

        public override void Sacar(decimal d)
        {
            if (Saldo - d <= 0) { Console.WriteLine($"Você não tem saldo o suficiente. Saldo: R${Saldo}"); return; }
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