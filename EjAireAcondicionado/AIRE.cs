namespace EjAireAcondicionado
{
    public class AIRE
    {
        private string _marca;
        private int _frigorias;
        private bool _split;
        private string _pais;
        private bool _frioSolo;
        private int _temperatura;
        private bool _encendido;

        public string Marca
        {
            get { return _marca; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _marca = value.ToUpper();
            }
        }

        public int Frigorias
        {
            get { return _frigorias; }
            set
            {
                if (value > 0)
                    _frigorias = value;
            }
        }

        public bool Split
        {
            get { return _split; }
            set { _split = value; }
        }

        public string Pais
        {
            get { return _pais; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _pais = value.ToUpper();
            }
        }

        public bool FrioSolo
        {
            get { return _frioSolo; }
            set { _frioSolo = value; }
        }
        public bool Encendido
        {
            get { return _encendido; }
        }

        public int Temperatura
        {
            get { return _temperatura; }
        }
        public string MODELO
        {
            get
            {
                string tipoFrio;

                if (FrioSolo)
                {
                    tipoFrio = "FS";
                }
                else
                {
                    tipoFrio = "FC";
                }

                string tipoSplit = "";

                if (Split)
                {
                    tipoSplit = "/S";
                }

                return Marca.Substring(0, 3) + Frigorias + Pais.Substring(0, 3) + tipoFrio + tipoSplit;
            }
        }
        public AIRE(string marca, int frigorias, bool split, string pais, bool frioSolo)
        {
            Marca = marca;
            Frigorias = frigorias;
            Split = split;
            Pais = pais;
            FrioSolo = frioSolo;

            _encendido = false;
            _temperatura = ObtenerMinimoTemperatura();
        }
        private int ObtenerMinimoTemperatura()
        {
            int minimo = 18;

            if (Split)
            {
                minimo -= 1;
            }

            return minimo;
        }
        private int ObtenerMaximoTemperatura()
        {
            if (FrioSolo)
            {
                if (Split)
                {
                    return 25;
                }

                return 24;
            }

            if (Split)
            {
                return 31;
            }

            return 30;
        }
        public void POWER()
        {
            _encendido = !_encendido;
        }
        public void SUBIR()
        {
            if (_encendido)
            {
                _temperatura = ObtenerMaximoTemperatura();
            }
            else
            {
                Console.WriteLine("El aire está apagado.");
                Console.ReadKey();
            }
        }
        public void SUBIR(int grados)
        {
            if (_encendido)
            {
                _temperatura += grados;

                if (_temperatura > ObtenerMaximoTemperatura())
                {
                    _temperatura = ObtenerMaximoTemperatura();
                }
            }
            else
            {
                Console.WriteLine("El aire está apagado.");
                Console.ReadKey();
            }
        }
        public void BAJAR()
        {
            if (_encendido)
            {
                _temperatura = ObtenerMinimoTemperatura();
            }
            else
            {
                Console.WriteLine("El aire está apagado.");
                Console.ReadKey();
            }
        }
        public void BAJAR(int grados)
        {
            if (_encendido)
            {
                _temperatura -= grados;

                if (_temperatura < ObtenerMinimoTemperatura())
                {
                    _temperatura = ObtenerMinimoTemperatura();
                }
            }
            else
            {
                Console.WriteLine("El aire está apagado.");
                Console.ReadKey();
            }
        }
    }
}