using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exercico_1_poo.Modelo
{
     public class Produto
    {
        private string _nome;

        public string Nome
        {
            get
            {
                return _nome;
            }
            set
            {
                _nome = value;
            }
        }

        public float Preco { get; set; }

        public Produto(float preco)
        {
            this.Nome = _nome;
            this.Preco = preco;
        }
    }
}