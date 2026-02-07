using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalleEpreuves
{
    public class Hibou
    {
        public void Executer(Action d)
        {
            if (d != null)
                d();
        }

        public T Executer<T>(Func<T> f)
        {
            return f();
        }

        public void Executer<T>(Action<T> f, T param)
        {
            if (f != null)
                f(param);
        }
    }
}
