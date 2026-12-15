namespace SystemRezerwacji
{
    public interface IPodsumowanie
    {
        string PobierzOpis();
    }

    public abstract class Bilet : IPodsumowanie
    {
        public int Rzad { get; set; }
        public int Miejsce { get; set; }
        public decimal CenaBazowa { get; set; }
        public decimal Ulga { get; set; }

        protected Bilet(int rzad, int miejsce, decimal cenaBazowa, decimal ulga)
        {
            Rzad = rzad;
            Miejsce = miejsce;
            CenaBazowa = cenaBazowa;
            Ulga = ulga;
        }

        public decimal ObliczCene()
        {
            return CenaBazowa * (1m - Ulga);
        }

        public virtual string PobierzOpis()
        {
            return $"Rzad: {Rzad}, Miejsce: {Miejsce}, Cena: {ObliczCene():0.00}zl";
        }
    }

    public class BiletNormalny : Bilet
    {
        private const decimal DomyslnaUlga = 0.0m;

        public BiletNormalny(int rzad, int miejsce, decimal cenaBazowa)
            : base(rzad, miejsce, cenaBazowa, DomyslnaUlga)
        {
        }

        public override string PobierzOpis()
        {
            return $"Normalny {base.PobierzOpis()}";
        }
    }

    public class BiletUlgowy : Bilet
    {
        private const decimal DomyslnaUlga = 0.3m;

        public BiletUlgowy(int rzad, int miejsce, decimal cenaBazowa)
            : base(rzad, miejsce, cenaBazowa, DomyslnaUlga)
        {
        }

        public override string PobierzOpis()
        {
            return $"Ulgowy {base.PobierzOpis()}";
        }
    }

    public class BiletStudencki : Bilet
    {
        private const decimal DomyslnaUlga = 0.51m;

        public BiletStudencki(int rzad, int miejsce, decimal cenaBazowa)
            : base(rzad, miejsce, cenaBazowa, DomyslnaUlga)
        {
        }

        public override string PobierzOpis()
        {
            return $"Studencki {base.PobierzOpis()}";
        }
    }
}
