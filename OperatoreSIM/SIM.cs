using System;
using System.Collections.Generic;
using System.Text;

namespace OperatoreSIM
{
    public class SIM
    {
        private long numeroProprietario;
        private double credito;
        private List<Telefonata> elencoTelefonate;

        public SIM(long numeroProprietario, double credito) 
        {
            this.numeroProprietario = numeroProprietario;
            this.credito = credito;
            this.elencoTelefonate = new List<Telefonata>();
        }

        public long NumeroPropietario 
        {
            get
            {
                return numeroProprietario;
            }
            set
            {
                numeroProprietario = value;
            }
        } 

        public double Credito
        {
            get
            {
                return credito;
            }
            set
            {
                credito = value;
            }
        
        }

        public List<Telefonata> ElencoTelefonate
        {
            get
            {
                return elencoTelefonate;
            }

        }

        public void InserimentoTelefonata()
        {
            string dest;
            long numDest;

            do
            {
                Console.WriteLine("Inserisci numero destinatario: ");
                dest = Console.ReadLine();
            } while (!long.TryParse(dest, out numDest) || dest.Length != 10);

            string durata;
            int numDurata;

            do
            {
                Console.WriteLine("Inserisci durata in minuti: ");
                durata = Console.ReadLine();
            } while (!int.TryParse(durata, out numDurata) || numDurata < 0 || numDurata > 1440);
            
            Telefonata telefonata = new Telefonata(numDest, numDurata);
            ElencoTelefonate.Add(telefonata);

            Console.WriteLine("Telefonata aggiunta con successo");
        }

        public int MinutiTot()
        {
            int min = 0;
            foreach (var telefonata in ElencoTelefonate)
            {
                min += telefonata.Durata;
            }

            return min;
        }

        public void InserimentoProprietario()
        {
            string prop;
            long numProp;
            do
            {
                Console.WriteLine("Inserisci numero proprietario:");
                prop = Console.ReadLine();

            } while (!long.TryParse(prop, out numProp) || prop.Length != 10);

            string credito;
            double numCredito;
            do
            {
                Console.WriteLine("Inserisci credito:");
                credito = Console.ReadLine();
            } while (!double.TryParse(credito, out numCredito) || numCredito <= 0 || numCredito > 999);

            this.NumeroPropietario = numProp;
            this.Credito = numCredito;
            return;
        }
        public int NumeroTelefonateSpecifiche()
        {
            int tot = 0;
            string dest;
            long numDest;
            do
            {
                Console.WriteLine("Inserisci numero destinatario:");
                dest = Console.ReadLine();

            } while (!long.TryParse(dest, out numDest) || dest.Length != 10);

            foreach (var telefonata in elencoTelefonate)
            {
                if (numDest == telefonata.NumeroDestinatario)
                {
                    tot++;
                }
            }

            return tot;
        }

        public string Info()
        {
            string info = "";
            info = $"Numero: {numeroProprietario}";
            info += $"\nCredito: {credito.ToString()}";
            info += $"\nTelefonate effettuate: {elencoTelefonate.Count}";
            string minTot = MinutiTot().ToString();
            info += $"\nMinuti totali: {minTot}";
            info += $"\nTelefonate: ";

            foreach (var telefonata in elencoTelefonate)
            {
               info += "\n" + telefonata.Info();
            }

            return info;
        }
        
    }
}
