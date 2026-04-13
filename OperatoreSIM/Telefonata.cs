using System;
using System.Collections.Generic;
using System.Text;

namespace OperatoreSIM
{
    public class Telefonata
    {
        private long numeroDestinatario;
        private int durata;

        public Telefonata(long numeroDestinatario, int durata)
        {
            this.numeroDestinatario = numeroDestinatario;
            this.durata = durata;
        }

        public int Durata
        {
            get
            {
                return durata;
            }
            
        }

        public long NumeroDestinatario
        {
            get
            {
                return numeroDestinatario;
            }
            
        }

        public string Info()
        {
            return $"Numero destinatario: {numeroDestinatario}, Durata telefonata: {durata} minuti";
        }
    }

    
}
