using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;

namespace sistema_bancario.Models
{
    public abstract class Conta
    {
        public string Titular { get; }

        public decimal Saldo { get; protected set; }

        protected Conta(string t, decimal s)
        {
            Titular = t;
            Saldo = s;
        }

        public virtual void Depositar(decimal d)
        {
            if (d <= 0) {Console.WriteLine("Valor inválido"); return;} 
            Saldo += d;
            Console.WriteLine($"Foi realizado um deposito de {d.ToString("C")}. Saldo Atual: {Saldo.ToString("C")}");
        }

        public virtual void Sacar(decimal d)
        {
            if (d <= 0) {Console.WriteLine("Valor inválido"); return;} 
            Saldo -= d;
            Console.WriteLine($"Foi realizado um saque de {d.ToString("C")}. Saldo Atual: {Saldo.ToString("C")}");
        }

        public virtual void Informacoes()
        {
            Console.WriteLine($"Titular: {Titular}");
        }
    }
}