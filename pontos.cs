using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRUPO_5_QUIZ
{
    internal class pontos
    {
        private static int certo = 0;
        private static int erro = 0;

        public int CERTO
        {
            get { return certo; }
            set { certo = value; }
        }

        public int ERRO
        {
            get { return erro; }
            set { erro = value; }

        }
    }
}
