public class AIRE
{
    private string _marca;
    private int _frigorias;
    private bool _split;
    private string _pais;
    private bool _frioSolo;
    private int _temperatura;
    private bool _encendido;
    public string Marca { get => _marca; set => _marca = value; }
    public int Frigorias { get => _frigorias; set => _frigorias = value; }
    public bool Split { get => _split; set => _split = value; }
    public string Pais
    {
        get => _pais;
        set => _pais = value?.ToUpper();
    }
    public bool FrioSolo { get => _frioSolo; set => _frioSolo = value; }
    public int Temperatura { get => _temperatura; }
    public bool Encendido { get => _encendido; }
    public string MODELO
    {
        get
        {
            string subMarca = _marca.Length >= 3 ? _marca.Substring(0, 3) : _marca;

            string subFrigorias = _frigorias.ToString();

            string subPais = _pais.Length >= 3 ? _pais.Substring(0, 3) : _pais;

            string tipoFrio = _frioSolo ? "FS" : "FC";

            string esSplit = _split ? "/S" : "";

            return $"{subMarca}{subFrigorias}{subPais}{tipoFrio}{esSplit}".ToUpper();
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
        _temperatura = Obtenerminimotemperatura();
    }
    private int Obtenerminimotemperatura()
    {

        return _split ? 17 : 18;
    }
    private int ObtenerMaximoTemperatura()
    {
        int maxBase = _frioSolo ? 24 : 30;

        return _split ? maxBase + 1 : maxBase;
    }
    private bool ValidarEncendido()
    {
        if (!_encendido)
        {
            Console.WriteLine("El equipo está apagado Enciéndalo primero.");
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadKey();
            return false;
        }
        return true;
    }
    public void POWER()
    {
        _encendido = !_encendido;
    }
    public void SUBIR(int grados)
    {
        if (!ValidarEncendido()) return;

        int maximo = ObtenerMaximoTemperatura();
        if (_temperatura + grados <= maximo)
        {
            _temperatura += grados;
        }
        else
        {
            _temperatura = maximo;
        }
    }
    public void SUBIR()
    {
        if (!ValidarEncendido()) return;
        _temperatura = ObtenerMaximoTemperatura();
    }
    public void BAJAR(int grados)
    {
        if (!ValidarEncendido()) return;

        int minimo = Obtenerminimotemperatura();
        if (_temperatura - grados >= minimo)
        {
            _temperatura -= grados;
        }
        else
        {
            _temperatura = minimo;
        }
    }

    public void BAJAR()
    {
        if (!ValidarEncendido()) return;
        _temperatura = Obtenerminimotemperatura();
    }
}